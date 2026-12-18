using DA.Eisbaden.Core.Domain;
using DA.Eisbaden.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DA.Eisbaden.WebAPI.Controllers
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	[Route("api/[controller]")]
	[ApiController]
	public class WaterBodyController(ILogger<WaterBodyController> logger, /*IConfiguration cfg,*/ DataContext ctx) : ControllerBase
	{
		[HttpGet]
		public async Task<IEnumerable<WaterBody>> GetAllWaterBodiesAsync()
		{
			return await ctx.WaterBodies/*.Include(wb => wb.Images)*/.ToListAsync();
		}
		[HttpGet("{waterBodyID}", Name = nameof(GetWaterBodyAsync))]
		public async Task<WaterBody?> GetWaterBodyAsync(int waterBodyID)
		{
			return await ctx.WaterBodies.Include(wb => wb.Images).FirstOrDefaultAsync(wb => wb.Id == waterBodyID);
		}

		[HttpPost]
		public async Task<IActionResult> AddWaterBodyAsync(WaterBody waterBody)
		{
			logger.LogDebug($"running {nameof(AddWaterBodyAsync)}");
			//ArgumentNullException.ThrowIfNull(waterBody);
			waterBody.Id = 0;
			await ctx.WaterBodies.AddAsync(waterBody);
			await ctx.SaveChangesAsync();
			// CreatedAtRoute statt CreatedAtAction: MVC entfernt das "Async"-Suffix aus Action-Namen, Routennamen bleiben unverändert
			return CreatedAtRoute(nameof(GetWaterBodyAsync), new { waterBodyID = waterBody.Id }, waterBody);
		}

		[HttpDelete]
		[Route("{waterBodyID}")]
		public async Task<IActionResult> DeleteWaterBodyAsync(int waterBodyID)
		{
			WaterBody? wbFromDB = await ctx.WaterBodies.FirstOrDefaultAsync(wb => wb.Id == waterBodyID);
			if (wbFromDB != null)
			{
				ctx.WaterBodies.Remove(wbFromDB);
				await ctx.SaveChangesAsync();
				return NoContent();
			}
			return NotFound();
		}
	}
}