using DA.Eisbaden.Infrastructure;
using DA.Eisbaden.TempCollector;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

// Liest die Wassertemperaturen der Seen (TempLookupUrl) und speichert sie in der Datenbank.
//   dotnet DA.Eisbaden.TempCollector.dll              -> Dienst: sofort ein Durchlauf, dann alle Collector:Interval
//   dotnet DA.Eisbaden.TempCollector.dll --once       -> ein Durchlauf, dann Ende
//   dotnet DA.Eisbaden.TempCollector.dll --dry-run    -> nur auslesen, nichts speichern (kombinierbar mit --once)

bool runOnce = args.Contains("--once");
bool dryRun = args.Contains("--dry-run");
string[] configArgs = args.Where(a => a is not "--once" and not "--dry-run").ToArray();

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
	Args = configArgs,
	// Konfiguration neben der DLL suchen, nicht im Arbeitsverzeichnis (systemd startet sonst in "/")
	ContentRootPath = AppContext.BaseDirectory,
});

// Geheimnisse (Connection String) wie bei der WebAPI in einer nicht eingecheckten Datei
builder.Configuration.AddJsonFile("appsettings.local.json", optional: true);
string? connstring = builder.Configuration.GetConnectionString("captaintrips");
if (string.IsNullOrWhiteSpace(connstring))
	throw new InvalidOperationException("Connection string 'captaintrips' fehlt oder ist leer (appsettings.local.json oder Umgebungsvariable ConnectionStrings__captaintrips).");

builder.Services.AddSystemd();   // ohne systemd wirkungslos; mit systemd: Type=notify und Logs im Journal-Format
builder.Services.AddDbContext<DataContext>(o => o.UseMySQL(connstring));
builder.Services.Configure<CollectorOptions>(builder.Configuration.GetSection(CollectorOptions.Section));
builder.Services.PostConfigure<CollectorOptions>(o => { o.RunOnce |= runOnce; o.DryRun |= dryRun; });
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<TemperatureCollector>();
builder.Services.AddHttpClient<WaterTemperatureSiteScraper>((sp, http) =>
{
	http.Timeout = TimeSpan.FromSeconds(30);
	http.DefaultRequestHeaders.UserAgent.ParseAdd(sp.GetRequiredService<IOptions<CollectorOptions>>().Value.UserAgent);
});
builder.Services.AddHostedService<CollectorWorker>();

builder.Build().Run();
