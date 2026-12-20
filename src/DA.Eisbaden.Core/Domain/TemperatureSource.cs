using System.Text.Json.Serialization;

namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// Herkunft eines <see cref="TemperatureEntry"/>. In der DB als int gespeichert, im JSON als Text ("Manual"/"Collector").
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<TemperatureSource>))]
	public enum TemperatureSource
	{
		/// <summary>Von Hand erfasst (API, Testdaten). Der Collector fasst solche Werte nie an.</summary>
		Manual = 0,
		/// <summary>Vom DA.Eisbaden.TempCollector gespeichert. Der Collector darf solche Werte korrigieren.</summary>
		Collector = 1,
	}
}
