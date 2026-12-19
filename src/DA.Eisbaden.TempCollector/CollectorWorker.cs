using Microsoft.Extensions.Options;

namespace DA.Eisbaden.TempCollector
{
	/// <ChangeLog>
	/// <Create Datum="19.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// Zeitplan: ein Durchlauf direkt beim Start, danach alle <see cref="CollectorOptions.Interval"/>.
	/// Mit --once genau ein Durchlauf, danach beendet sich das Programm (Exit-Code 1 bei Fehlern).
	/// </summary>
	public class CollectorWorker(
		IServiceScopeFactory scopes,
		IOptions<CollectorOptions> options,
		IHostApplicationLifetime lifetime,
		ILogger<CollectorWorker> logger) : BackgroundService
	{
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			var opt = options.Value;
			using var timer = new PeriodicTimer(opt.Interval);
			do
			{
				bool ok = await RunOnceAsync(stoppingToken);
				if (opt.RunOnce)
				{
					Environment.ExitCode = ok ? 0 : 1;
					lifetime.StopApplication();
					return;
				}
				logger.LogInformation("Nächster Durchlauf in {Interval}", opt.Interval);
			}
			while (await timer.WaitForNextTickAsync(stoppingToken));
		}

		private async Task<bool> RunOnceAsync(CancellationToken ct)
		{
			try
			{
				// pro Durchlauf ein frischer DataContext (Scoped), sonst wächst der ChangeTracker über Tage
				using var scope = scopes.CreateScope();
				return await scope.ServiceProvider.GetRequiredService<TemperatureCollector>().RunAsync(ct);
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
				return true;
			}
			catch (Exception ex)
			{
				// z. B. Datenbank nicht erreichbar: protokollieren und beim nächsten Intervall erneut versuchen
				logger.LogError(ex, "Durchlauf fehlgeschlagen");
				return false;
			}
		}
	}
}
