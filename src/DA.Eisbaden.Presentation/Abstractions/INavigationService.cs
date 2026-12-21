using System;
using System.Collections.Generic;
using System.Text;

namespace DA.Eisbaden.Presentation.Abstractions
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	/// <summary>
	/// Seitenwechsel aus ViewModels heraus, ohne dass diese WPF/MAUI kennen.
	/// Die App setzt die Schnittstelle mit Shell-Navigation um; Tests verwenden eine Attrappe.
	/// </summary>
	public interface INavigationService
	{
		/// <summary>Öffnet die Temperatur-Erfassungsseite.</summary>
		/// <param name="date">
		/// Tag, dessen Eintrag bearbeitet werden soll; <c>null</c>, um einen neuen Eintrag anzulegen.
		/// </param>
		Task GoToEntryAsync(DateOnly? date);

		/// <summary>Kehrt zur vorherigen Seite zurück, z. B. nach dem Speichern auf der Erfassungsseite.</summary>
		Task GoBackAsync();
		/// <summary>
		/// Öffnet die Page zum Bearbeiten von Gewässern
		/// </summary>
		Task GoToWaterBodyAsync(int Id);

		/// <summary>
		/// Öffnet die Page zum Neuanlegen von Gewässern
		/// </summary>
		Task GoToNewWaterBodyAsync();
	}
}