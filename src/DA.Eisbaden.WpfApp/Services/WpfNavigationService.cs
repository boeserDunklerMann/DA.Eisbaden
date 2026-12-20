using DA.Eisbaden.Presentation.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace DA.Eisbaden.WpfApp.Services
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// WPF-Umsetzung von <see cref="INavigationService"/>: Seiten werden aus dem DI-Container geholt
	/// und als Objekt an den <see cref="Frame"/> übergeben. (<c>Frame.Navigate(Uri)</c> würde die Seite
	/// selbst mit dem parameterlosen Konstruktor erzeugen – ohne DI.)
	/// </summary>
	public sealed class WpfNavigationService(IServiceProvider services) : INavigationService
	{
		private Frame? _frame;

		/// <summary>Legt den Frame fest, in dem navigiert wird (vom MainWindow aufgerufen).</summary>
		public void Initialize(Frame frame) => _frame = frame ?? throw new ArgumentNullException(nameof(frame));

		/// <summary>Holt die Seite <typeparamref name="TPage"/> aus dem Container und zeigt sie an.</summary>
		public void NavigateTo<TPage>() where TPage : Page
		{
			Frame frame = _frame ?? throw new InvalidOperationException($"{nameof(WpfNavigationService)} wurde nicht initialisiert.");
			frame.Navigate(services.GetRequiredService<TPage>());
		}

		public Task GoToEntryAsync(DateOnly? date)
		{
			// TODO: Erfassungsseite (EntryPage + EntryViewModel) gibt es noch nicht
			throw new NotImplementedException("Die Erfassungsseite ist noch nicht umgesetzt.");
		}

		public Task GoBackAsync()
		{
			if (_frame?.CanGoBack == true)
				_frame.GoBack();
			return Task.CompletedTask;
		}
	}
}
