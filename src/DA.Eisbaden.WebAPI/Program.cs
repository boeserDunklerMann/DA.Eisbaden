
using DA.Eisbaden.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DA.Eisbaden.WebAPI
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			builder.Configuration.AddJsonFile("appsettings.local.json", false);  // there are some secrets which will not be committed to git
			string connstring = builder.Configuration.GetConnectionString("captaintrips") ?? throw new InvalidOperationException("Connection string 'captaintrips' fehlt in appsettings.local.json.");
			if (connstring != null)
				builder.Services.AddDbContext<DataContext>(options => options.UseMySQL(connstring));
			else
				throw new NullReferenceException(nameof(connstring));
			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			//app.UseHttpsRedirection();

			// liefert wwwroot/eisbaden.html aus (lokal z. B. http://localhost:5195/eisbaden.html);
			// produktiv liefert nginx die Seite aus. UseDefaultFiles greift nur bei einer index.html.
			app.UseDefaultFiles();
			app.UseStaticFiles();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
