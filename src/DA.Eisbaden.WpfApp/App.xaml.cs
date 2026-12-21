using DA.Eisbaden.Core.Abstractions;
using DA.Eisbaden.Infrastructure;
using DA.Eisbaden.Presentation.Abstractions;
using DA.Eisbaden.Presentation.ViewModels;
using DA.Eisbaden.WpfApp.Services;
using DA.Eisbaden.WpfApp.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace DA.Eisbaden.WpfApp
{
	/// <ChangeLog>
	/// <Change Datum="20.12.2026" Entwickler="Claude">DI-Container (Generic Host) aufbauen; MainWindow aus dem Container starten</Change>
	/// </ChangeLog>
	public partial class App : Application
	{
		private IHost? _host;

		protected override async void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
			{
				Args = e.Args,
				// Konfiguration neben der EXE suchen, nicht im Arbeitsverzeichnis
				ContentRootPath = AppContext.BaseDirectory,
			});

			// Geheimnisse (Connection String) wie bei WebAPI/TempCollector in einer nicht eingecheckten Datei
			builder.Configuration.AddJsonFile("appsettings.local.json", optional: true);
			string? connstring = builder.Configuration.GetConnectionString("captaintrips");
			if (string.IsNullOrWhiteSpace(connstring))
			{
				MessageBox.Show(
					"Connection string 'captaintrips' fehlt oder ist leer (appsettings.local.json oder Umgebungsvariable ConnectionStrings__captaintrips).",
					"Eisbaden", MessageBoxButton.OK, MessageBoxImage.Error);
				Shutdown(1);
				return;
			}

			// Transient: jede Seite (und damit jedes ViewModel) bekommt einen eigenen DbContext,
			// statt dass ein einziger Context über die ganze Laufzeit der App wächst.
			builder.Services.AddDbContext<DataContext>(o => o.UseMySQL(connstring), ServiceLifetime.Transient, ServiceLifetime.Singleton);
			builder.Services.AddTransient<IEisbadenRepository>(sp => sp.GetRequiredService<DataContext>());

			builder.Services.AddSingleton<WpfNavigationService>();
			builder.Services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<WpfNavigationService>());

			// Pagess und ihre ViewModels im DI-Container registrieren
			builder.Services.AddTransient<OverviewViewModel>();
			builder.Services.AddTransient<OverviewPage>();
			builder.Services.AddTransient<WaterBodyEditViewModel>();
			builder.Services.AddTransient<WaterBodyEditPage>();

			builder.Services.AddSingleton<MainWindow>();
			builder.Services.AddSingleton<IFileDialogService, WpfFileDialogService>();

			_host = builder.Build();
			await _host.StartAsync();

			MainWindow = _host.Services.GetRequiredService<MainWindow>();
			MainWindow.Show();
		}

		protected override async void OnExit(ExitEventArgs e)
		{
			if (_host is not null)
			{
				await _host.StopAsync();
				_host.Dispose();
			}
			base.OnExit(e);
		}
	}
}
