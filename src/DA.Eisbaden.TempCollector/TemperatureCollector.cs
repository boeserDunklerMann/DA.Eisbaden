using DA.Eisbaden.Core.Domain;
using DA.Eisbaden.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DA.Eisbaden.TempCollector
{
	/// <ChangeLog>
	/// <Create Datum="19.12.2026" Entwickler="Claude" />
	/// <Change Datum="20.12.2026" Entwickler="Claude">eigene Werte korrigieren (Quelle zeigt kurz nach Mitternacht für "Heute" erst die Prognose)</Change>
	/// </ChangeLog>
	/// <summary>
	/// Ein Durchlauf: für jeden See mit TempLookupUrl die Quellseite lesen und die Tageswerte speichern.
	/// Pro See und Tag gibt es höchstens einen Wert.
	/// - Von Hand erfasste Werte (<see cref="TemperatureSource.Manual"/>) werden nie angefasst.
	/// - Eigene Werte (<see cref="TemperatureSource.Collector"/>) werden korrigiert, wenn die Quelle später etwas anderes liefert:
	///   kurz nach Mitternacht zeigt wassertemperatur.site unter "Heute" noch die Prognose, der tatsächliche Wert kommt im Lauf des Tages.
	///   Spätestens der "Gestern"-Wert am Folgetag ist endgültig.
	/// </summary>
	public class TemperatureCollector(
		DataContext ctx,
		WaterTemperatureSiteScraper scraper,
		IOptions<CollectorOptions> options,
		TimeProvider time,
		ILogger<TemperatureCollector> logger)
	{
		private readonly CollectorOptions opt = options.Value;

		/// <returns>true, wenn alle Seen fehlerfrei verarbeitet wurden</returns>
		public async Task<bool> RunAsync(CancellationToken ct)
		{
			var tz = TimeZoneInfo.FindSystemTimeZoneById(opt.TimeZone);
			var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time.GetUtcNow(), tz).DateTime);

			var lakes = await ctx.WaterBodies
				.Where(wb => wb.TempLookupUrl != null && wb.TempLookupUrl != "")
				.OrderBy(wb => wb.Id)
				.ToListAsync(ct);
			logger.LogInformation("Durchlauf für {Date:yyyy-MM-dd}: {Count} Seen mit TempLookupUrl{DryRun}",
				today, lakes.Count, opt.DryRun ? " (dry run, es wird nichts gespeichert)" : "");

			bool allOk = true;
			for (int i = 0; i < lakes.Count; i++)
			{
				if (i > 0)
					await Task.Delay(opt.DelayBetweenRequests, ct);
				try
				{
					await CollectAsync(lakes[i], today, tz, ct);
				}
				catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
				{
					// ein kaputter See soll die anderen nicht aufhalten
					allOk = false;
					logger.LogError(ex, "Fehler bei {Lake} ({Url})", lakes[i].Name, lakes[i].TempLookupUrl);
				}
			}

			if (!opt.DryRun)
				await ctx.SaveChangesAsync(ct);
			return allOk;
		}

		private async Task CollectAsync(WaterBody lake, DateOnly today, TimeZoneInfo tz, CancellationToken ct)
		{
			string url = lake.TempLookupUrl!;
			if (!WaterTemperatureSiteScraper.CanHandle(url))
			{
				logger.LogWarning("{Lake}: {Url} wird nicht unterstützt (nur https://{Host}), übersprungen", lake.Name, url, WaterTemperatureSiteScraper.Host);
				return;
			}

			var result = await scraper.ReadAsync(url, ct);
			await SaveDayAsync(lake, today, result.Today, "Heute", tz, ct);
			if (opt.BackfillYesterday)
				await SaveDayAsync(lake, today.AddDays(-1), result.Yesterday, "Gestern", tz, ct);
		}

		private async Task SaveDayAsync(WaterBody lake, DateOnly day, double? celsius, string label, TimeZoneInfo tz, CancellationToken ct)
		{
			if (celsius is not double value)
				return;
			if (value < opt.MinPlausibleCelsius || value > opt.MaxPlausibleCelsius)
			{
				logger.LogWarning("{Lake}: {Label} = {Value} °C ist unplausibel, verworfen", lake.Name, label, value);
				return;
			}
			string dryRun = opt.DryRun ? " – dry run, nicht gespeichert" : "";

			// Tagesgrenzen in der lokalen Zeitzone (DB speichert UTC)
			var dayStart = AtLocalTime(day, TimeOnly.MinValue, tz);
			var dayEnd = AtLocalTime(day.AddDays(1), TimeOnly.MinValue, tz);
			var existing = await ctx.Set<TemperatureEntry>()
				.Where(te => te.WaterBodyId == lake.Id && te.MeasureDate >= dayStart && te.MeasureDate < dayEnd)
				.ToListAsync(ct);

			// 1. Von Hand erfasst: hat immer Vorrang
			if (existing.Any(te => te.Source == TemperatureSource.Manual))
			{
				logger.LogInformation("{Lake}: für {Day:yyyy-MM-dd} gibt es einen von Hand erfassten Wert, {Value} °C ({Label}) nicht gespeichert",
					lake.Name, day, value, label);
				return;
			}

			// 2. Eigener Wert vorhanden: korrigieren, falls die Quelle inzwischen etwas anderes sagt (Prognose -> tatsächlicher Wert)
			var own = existing.FirstOrDefault();
			if (own != null)
			{
				if (Math.Abs(own.TempInCelsius - value) < 0.001)
				{
					logger.LogInformation("{Lake}: {Day:yyyy-MM-dd} unverändert {Value} °C ({Label})", lake.Name, day, value, label);
					return;
				}
				logger.LogInformation("{Lake}: {Day:yyyy-MM-dd} korrigiert von {Old} auf {Value} °C ({Label}){DryRun}",
					lake.Name, day, own.TempInCelsius, value, label, dryRun);
				if (!opt.DryRun)
					own.TempInCelsius = value;
				return;
			}

			// 3. Noch nichts da: neu anlegen
			var measureDate = AtLocalTime(day, opt.MeasureTimeOfDay, tz);
			logger.LogInformation("{Lake}: {Value} °C für {Date:yyyy-MM-dd HH:mm zzz} ({Label}) gespeichert{DryRun}",
				lake.Name, value, measureDate, label, dryRun);
			if (!opt.DryRun)
				ctx.Add(new TemperatureEntry { WaterBodyId = lake.Id, MeasureDate = measureDate, TempInCelsius = value, Source = TemperatureSource.Collector });
		}

		/// <summary>Lokales Datum + Uhrzeit in der Zeitzone als DateTimeOffset mit korrektem Offset (Sommer-/Winterzeit).</summary>
		private static DateTimeOffset AtLocalTime(DateOnly day, TimeOnly timeOfDay, TimeZoneInfo tz)
		{
			var local = day.ToDateTime(timeOfDay, DateTimeKind.Unspecified);
			return new DateTimeOffset(local, tz.GetUtcOffset(local));
		}
	}
}
