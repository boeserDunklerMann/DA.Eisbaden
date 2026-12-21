using DA.Eisbaden.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Eisbaden.Core.Abstractions
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	/// <summary>
	/// Speichert und lädt Einträge. Die Implementierung entscheidet, wo die Daten liegen
	/// (im Arbeitsspeicher, in SQLite, ...); ViewModels und Services kennen nur diese Schnittstelle.
	/// </summary>
	public interface IEisbadenRepository
	{
		/// <summary>
		/// Liefert alle Gewässer, alphabetisch sortiert
		/// </summary
		Task<IReadOnlyList<WaterBody>> GetAllWaterBodiesAsync(CancellationToken cancellationToken = default);
		/// <summary>
		/// Liefert alle Temperatur-Einträge eines Gewässers
		/// </summary>
		Task<IReadOnlyList<TemperatureEntry>> GetTemperatureEntriesByWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default);

		Task<WaterBody> GetWaterBodyByIDAsync(int waterBodyId, CancellationToken cancellationToken = default);
		Task<int> SaveRepositoryAsync(CancellationToken cancellationToken = default);
		/// <summary>
		/// Speichert eines neues Gewässer
		/// </summary>
		Task<int> SaveNewWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default);
		/// <summary>
		/// Löscht ein Gewässer, incl. der dazugehörigen Temperaturmesswerte
		/// </summary>
		Task<int> DeleteWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default);
		/// <summary>
		/// Entfernt ein Bild zu einem Gewässer
		/// </summary>
		Task<int> DeleteWaterBodyImageAsync(WaterBodyImage image, CancellationToken cancellationToken = default);
	}
}
