using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace DA.Eisbaden.WpfApp.Converters
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// Wandelt Bilddaten (<c>byte[]</c>, z. B. JPEG/PNG) in eine <see cref="BitmapImage"/>.
	/// Optionaler ConverterParameter: Zielbreite in Pixeln – das Bild wird dann gleich verkleinert dekodiert,
	/// was bei großen Fotos in kleinen Kacheln viel Speicher spart.
	/// Ungültige Daten ergeben <c>null</c> (kein Bild) statt einer Exception.
	/// </summary>
	[ValueConversion(typeof(byte[]), typeof(BitmapImage))]
	public sealed class ByteArrayToImageSourceConverter : IValueConverter
	{
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			if (value is not byte[] { Length: > 0 } bytes)
				return null;

			try
			{
				var image = new BitmapImage();
				image.BeginInit();
				image.CacheOption = BitmapCacheOption.OnLoad;   // Stream kann danach geschlossen werden
				if (parameter is not null && int.TryParse(parameter.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) && width > 0)
					image.DecodePixelWidth = width;
				image.StreamSource = new MemoryStream(bytes, writable: false);
				image.EndInit();
				image.Freeze();
				return image;
			}
			catch (Exception ex) when (ex is NotSupportedException or FileFormatException or InvalidOperationException or ArgumentException)
			{
				return null;
			}
		}

		public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
			=> throw new NotSupportedException();
	}
}
