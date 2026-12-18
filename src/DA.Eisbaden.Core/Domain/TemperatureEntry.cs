using System.ComponentModel.DataAnnotations;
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
		/// <summary>
		/// Messzeitpunkt. Nullable, damit [Required] greift: ein fehlendes measureDate im Request gibt 400 statt 0001-01-01.
		/// In der DB bleibt die Spalte NOT NULL (EF wertet [Required] aus) und wird als UTC gespeichert (DateTimeOffsetToUtcConverter).
		/// </summary>
		[Required]
		public DateTimeOffset? MeasureDate { get; set; }
		public double TempInCelsius { get; set; }
		/// <summary>
		/// Fremdschlüssel auf <see cref="WaterBody"/>. Wird nicht serialisiert: die Zuordnung ergibt sich aus der Route.
		/// </summary>
		[JsonIgnore]
		public int WaterBodyId { get; set; }
		[JsonIgnore]
		public virtual WaterBody? WaterBody { get; set; }
	}
}