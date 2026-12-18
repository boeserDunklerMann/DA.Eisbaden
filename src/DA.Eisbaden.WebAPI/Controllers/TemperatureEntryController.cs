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
	public class TemperatureEntryController(DataContext ctx) : ControllerBase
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
	}
}
