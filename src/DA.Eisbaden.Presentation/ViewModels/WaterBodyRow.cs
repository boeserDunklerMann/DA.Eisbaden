using DA.Eisbaden.Core.Domain;

namespace DA.Eisbaden.Presentation.ViewModels
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	/// <summary>Reord zur Darstellung von Gewässern (in ner Tabelle z.B.)</summary>
	public sealed record WaterBodyRow(int Id, string Name, double Latitude, double Longitude, string? LookupUrl)
	{
		public static WaterBodyRow From(WaterBody waterBody)
		{
			ArgumentNullException.ThrowIfNull(waterBody);
			return new WaterBodyRow(waterBody.Id, waterBody.Name, waterBody.Latitude, waterBody.Longitude, waterBody.TempLookupUrl);
		}
	}
}