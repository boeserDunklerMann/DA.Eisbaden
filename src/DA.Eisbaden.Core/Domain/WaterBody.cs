namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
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
	}
}