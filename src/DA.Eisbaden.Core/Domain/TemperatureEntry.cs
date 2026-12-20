using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// <Change Datum="20.12.2026" Entwickler="Claude">add Source</Change>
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
		/// Herkunft des Werts. Die API setzt bei POST/PUT immer <see cref="TemperatureSource.Manual"/>,
		/// nur der TempCollector schreibt <see cref="TemperatureSource.Collector"/> und darf nur solche Werte korrigieren.
		/// Bestehende Datenbanken brauchen die Spalte: etc/sql/2026-12-20_TemperatureEntry_add_Source.sql
		/// </summary>
		public TemperatureSource Source { get; set; } = TemperatureSource.Manual;
		/// <summary>
		/// Fremdschlüssel auf <see cref="WaterBody"/>. Wird nicht serialisiert: die Zuordnung ergibt sich aus der Route.
		/// </summary>
		[JsonIgnore]
		public int WaterBodyId { get; set; }
		[JsonIgnore]
		public virtual WaterBody? WaterBody { get; set; }
	}
}