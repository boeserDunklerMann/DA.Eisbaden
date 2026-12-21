using DA.Eisbaden.Presentation.Abstractions;
using Microsoft.Win32;

namespace DA.Eisbaden.WpfApp.Services
{
	/// <ChangeLog>
	/// <Create Datum="21.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	internal sealed class WpfFileDialogService : IFileDialogService
	{
		public string? OpenFile(string searchPattern = "*")
		{
			var dlg = new OpenFileDialog()
			{
				Title = "Datei öffnen",
				Filter = searchPattern,
				CheckFileExists = true,
				Multiselect = false
			};
			return dlg.ShowDialog() == true ? dlg.FileName : null;
		}
	}
}