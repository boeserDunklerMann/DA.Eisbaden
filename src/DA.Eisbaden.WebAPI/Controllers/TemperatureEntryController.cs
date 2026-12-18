using DA.Eisbaden.Core.Domain;
using DA.Eisbaden.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DA.Eisbaden.WebAPI.Controllers
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	[Route("api/WaterBody/{waterBodyID}/temperatures")]
	[ApiController]
	public class TemperatureEntryController(DataContext ctx, ILogger<TemperatureEntryController> logger) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<TemperatureEntry>>> GetAllTempsByWaterBodyAsync(int waterBodyID)
		{
			if (!await ctx.WaterBodies.AnyAsync(wb => wb.Id == waterBodyID))
				return NotFound($"WaterBody with ID {waterBodyID} not found");

			return await ctx.Set<TemperatureEntry>()
				.Where(te => te.WaterBodyId == waterBodyID)
				.OrderBy(te => te.MeasureDate)
				.ToListAsync();
		}

		[HttpGet("{temperatureEntryID}", Name = nameof(GetTemperatureEntryAsync))]
		public async Task<ActionResult<TemperatureEntry>> GetTemperatureEntryAsync(int waterBodyID, int temperatureEntryID)
		{
			TemperatureEntry? teFromDB = await ctx.Set<TemperatureEntry>()
				.FirstOrDefaultAsync(te => te.Id == temperatureEntryID && te.WaterBodyId == waterBodyID);
			if (teFromDB == null)
				return NotFound($"TemperatureEntry with ID {temperatureEntryID} not found");
			return teFromDB;
		}

		[HttpDelete("{temperatureEntryID}")]
		public async Task<IActionResult> DeleteTemperatureEntryAsync(int waterBodyID, int temperatureEntryID)
		{
			if (!await ctx.WaterBodies.AnyAsync(wb => wb.Id == waterBodyID))
				return NotFound($"WaterBody with ID {waterBodyID} not found");

			// Direkt in der DB suchen statt in wb.TemperatureEntries (die wird ohne Include nicht geladen).
			// Der Filter auf WaterBodyId stellt sicher, dass der Wert zu diesem Gewässer gehört.
			TemperatureEntry? teFromDB = await ctx.Set<TemperatureEntry>()
				.FirstOrDefaultAsync(te => te.Id == temperatureEntryID && te.WaterBodyId == waterBodyID);
			if (teFromDB == null)
				return NotFound($"TemperatureEntry with ID {temperatureEntryID} not found");

			ctx.Remove(teFromDB);
			await ctx.SaveChangesAsync();
			return NoContent();
		}

		[HttpPost]
		public async Task<IActionResult> AddTemperatureEntryAsync(int waterBodyID, TemperatureEntry temperatureEntry)
		{
			logger.LogDebug("running {Action}", nameof(AddTemperatureEntryAsync));
			if (!await ctx.WaterBodies.AnyAsync(wb => wb.Id == waterBodyID))
				return NotFound($"WaterBody with ID {waterBodyID} not found");

			temperatureEntry.Id = 0;
			temperatureEntry.WaterBodyId = waterBodyID;     // Zuordnung aus der Route, WaterBodyId ist [JsonIgnore]
			ctx.Add(temperatureEntry);
			await ctx.SaveChangesAsync();
			// CreatedAtRoute statt CreatedAtAction: MVC entfernt das "Async"-Suffix aus Action-Namen, Routennamen bleiben unverändert
			return CreatedAtRoute(nameof(GetTemperatureEntryAsync),
				new { waterBodyID, temperatureEntryID = temperatureEntry.Id }, temperatureEntry);
		}
	}
}
