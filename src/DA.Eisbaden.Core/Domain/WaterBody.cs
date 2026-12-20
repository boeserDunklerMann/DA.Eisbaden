namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// <Change Datum="19.12.2026" Entwickler="DA">add prop TempLookupUrl</Change>
	/// <Change Datum="20.12.2026" Entwickler="DA">add override ToString()</Change>
	/// </ChangeLog>
	/// <summary>
	/// Defines a Gewässer
	/// </summary>
	public class WaterBody : DomainBase
	{
		public double Latitude { get; set; }
		public double Longitude { get; set; }
		public required string Name { get; set; }
		public ICollection<TemperatureEntry> TemperatureEntries { get; set; } = [];
		public ICollection<WaterBodyImage> Images { get; set; } = [];
		/// <summary>
		/// URL zum Abfragen der aktuellen Temperatur
		/// </summary>
		public string? TempLookupUrl { get; set; }
#if DEBUG
		public override string ToString() => Name;
#endif
	}
}
