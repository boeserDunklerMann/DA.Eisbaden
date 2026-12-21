using System;
using System.Collections.Generic;
using System.Text;

namespace DA.Eisbaden.Presentation.Abstractions
{
	/// <ChangeLog>
	/// <Create Datum="21.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	/// <summary>Öffnet FileOpenDialog</summary>
	public interface IFileDialogService
	{
		/// <summary>
		/// die Implementierung muss den OpenFile-Dialog mit angegebener SearchPattern öffnen und den gewählten Dateinamen zurückgeben/>
		/// </summary>
		/// <param name="searchPattern">das Suchpattern</param>
		/// <returns>den gewählten Dateinamen oder <see cref="null" bei Abbruch/></returns>
		string? OpenFile(string searchPattern = "*");
	}
}