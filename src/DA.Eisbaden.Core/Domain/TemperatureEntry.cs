using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public class TemperatureEntry
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public DateTime MeasureDate { get; set; }
		public double TempInCelsius { get; set; }
		[JsonIgnore]
		public virtual WaterBody? WaterBody { get; set; }
	}
}