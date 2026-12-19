using AngleSharp.Html.Parser;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DA.Eisbaden.TempCollector
{
	/// <ChangeLog>
	/// <Create Datum="19.12.2026" Entwickler="Claude" />
	/// </ChangeLog>
	/// <summary>
	/// Liest die aktuellen Wassertemperaturen von wassertemperatur.site.
	/// Die Seite enthält Blöcke der Form
	/// <c>&lt;div class="temp-block"&gt;&lt;div class="temp-value"&gt;3.1&lt;span&gt;°C&lt;/span&gt;&lt;/div&gt;&lt;div class="temp-label"&gt;Heute&lt;/div&gt;&lt;/div&gt;</c>
	/// </summary>
	public partial class WaterTemperatureSiteScraper(HttpClient http, ILogger<WaterTemperatureSiteScraper> logger)
	{
		public const string Host = "wassertemperatur.site";

		public record Result(double? Today, double? Yesterday);

		public static bool CanHandle(string url) =>
			Uri.TryCreate(url, UriKind.Absolute, out var uri)
			&& uri.Scheme == Uri.UriSchemeHttps
			&& (uri.Host == Host || uri.Host.EndsWith("." + Host, StringComparison.OrdinalIgnoreCase));

		public async Task<Result> ReadAsync(string url, CancellationToken ct)
		{
			string html = await http.GetStringAsync(url, ct);
			return Parse(html, url);
		}

		/// <summary>Öffentlich, damit sich das Parsen ohne Netzwerk testen lässt.</summary>
		public Result Parse(string html, string source = "")
		{
			var document = new HtmlParser().ParseDocument(html);
			double? today = null, yesterday = null;

			foreach (var block in document.QuerySelectorAll(".temp-block"))
			{
				string label = block.QuerySelector(".temp-label")?.TextContent.Trim() ?? "";
				string valueText = block.QuerySelector(".temp-value")?.TextContent ?? "";
				var match = NumberRegex().Match(valueText);
				if (!match.Success)
					continue;
				double value = double.Parse(match.Value.Replace(',', '.'), CultureInfo.InvariantCulture);

				if (label.Equals("Heute", StringComparison.OrdinalIgnoreCase))
					today = value;
				else if (label.Equals("Gestern", StringComparison.OrdinalIgnoreCase))
					yesterday = value;
			}

			if (today == null)
				logger.LogWarning("Kein \"Heute\"-Wert gefunden in {Source} – hat sich der Aufbau der Seite geändert?", source);
			return new Result(today, yesterday);
		}

		[GeneratedRegex(@"-?\d+(?:[.,]\d+)?")]
		private static partial Regex NumberRegex();
	}
}
