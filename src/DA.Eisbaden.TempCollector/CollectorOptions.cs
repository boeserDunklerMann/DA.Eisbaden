namespace DA.Eisbaden.TempCollector
{
	/// <ChangeLog>
	/// <Create Datum="19.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// Einstellungen aus dem Abschnitt "Collector" der appsettings.json.
	/// </summary>
	public class CollectorOptions
	{
		public const string Section = "Collector";

		/// <summary>Abstand zwischen zwei Durchläufen. Der erste läuft direkt beim Start.</summary>
		public TimeSpan Interval { get; set; } = TimeSpan.FromHours(6);

		/// <summary>Pause zwischen zwei Seen, damit wir die Quellseite nicht mit Anfragen überhäufen.</summary>
		public TimeSpan DelayBetweenRequests { get; set; } = TimeSpan.FromSeconds(2);

		/// <summary>Uhrzeit, mit der ein Tageswert gespeichert wird (die Quelle liefert nur "Heute"/"Gestern", keine Uhrzeit).</summary>
		public TimeOnly MeasureTimeOfDay { get; set; } = new(6, 0);

		/// <summary>Zeitzone, in der "Heute" und "Gestern" gemeint sind.</summary>
		public string TimeZone { get; set; } = "Europe/Berlin";

		/// <summary>Fehlt der Vortag, wird er aus dem "Gestern"-Wert der Quelle nachgetragen.</summary>
		public bool BackfillYesterday { get; set; } = true;

		/// <summary>Plausibilitätsgrenzen für Wassertemperaturen in °C; Werte außerhalb werden verworfen.</summary>
		public double MinPlausibleCelsius { get; set; } = -2;
		public double MaxPlausibleCelsius { get; set; } = 40;

		/// <summary>User-Agent für die Abfragen der Quellseite.</summary>
		public string UserAgent { get; set; } = "DA.Eisbaden.TempCollector/1.0";

		/// <summary>Kommandozeile --once: einmal laufen und beenden (z. B. für Tests oder einen systemd-Timer).</summary>
		public bool RunOnce { get; set; }

		/// <summary>Kommandozeile --dry-run: nur auslesen und protokollieren, nichts speichern.</summary>
		public bool DryRun { get; set; }
	}
}
