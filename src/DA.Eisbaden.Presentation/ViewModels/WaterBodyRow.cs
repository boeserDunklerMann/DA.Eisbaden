using DA.Eisbaden.Core.Domain;

namespace DA.Eisbaden.Presentation.ViewModels
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// <Change Datum="20.12.2026" Entwickler="Claude">add Images (Rohdaten, UI-neutral) samt CoverImage/HasImage/ImageCount</Change>
	/// </ChangeLog>
	/// <summary>Reord zur Darstellung von Gewässern (in ner Tabelle z.B.)</summary>
	/// <param name="Images">
	/// Bilddaten (z. B. JPEG/PNG) des Gewässers. Bewusst <c>byte[]</c> statt eines Bildtyps,
	/// damit das Presentation-Projekt frei von WPF/MAUI bleibt; die View wandelt per Converter um.
	/// </param>
	public sealed record WaterBodyRow(int Id, string Name, double Latitude, double Longitude, string? LookupUrl, IReadOnlyList<byte[]> Images)
	{
		/// <summary>Erstes Bild als Titelbild; <c>null</c>, wenn es keine Bilder gibt.</summary>
		public byte[]? CoverImage => Images.Count > 0 ? Images[0] : null;

		/// <summary><c>true</c>, wenn mindestens ein Bild vorhanden ist.</summary>
		public bool HasImage => Images.Count > 0;

		/// <summary>Anzahl der Bilder.</summary>
		public int ImageCount => Images.Count;

		public static WaterBodyRow From(WaterBody waterBody)
		{
			ArgumentNullException.ThrowIfNull(waterBody);
			List<byte[]> images = waterBody.Images
				.OrderBy(i => i.Id)
				.Where(i => i.Image is { Length: > 0 })
				.Select(i => i.Image!)
				.ToList();
			return new WaterBodyRow(waterBody.Id, waterBody.Name, waterBody.Latitude, waterBody.Longitude, waterBody.TempLookupUrl, images);
		}
	}
}
