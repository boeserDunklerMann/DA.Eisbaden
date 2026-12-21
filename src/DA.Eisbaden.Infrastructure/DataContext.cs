using DA.Eisbaden.Abstractions;
using DA.Eisbaden.Core.Abstractions;
using DA.Eisbaden.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DA.Eisbaden.Infrastructure
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IEisbadenRepository
	{
		/// <summary>
		/// Für Testzwecke (z. B. DA.Eisbaden.Cons.Test), wo es keinen DI-Container gibt.
		/// Die WebAPI nutzt weiterhin den Konstruktor mit <see cref="DbContextOptions{DataContext}"/> via AddDbContext.
		/// </summary>
		public DataContext(string connectionString)
			: this(new DbContextOptionsBuilder<DataContext>().UseMySQL(connectionString).Options)
		{ }

		public DbSet<WaterBody> WaterBodies { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<WaterBody>(entity =>
			{
				entity.HasKey(wb => wb.Id);
				entity.Property(wb => wb.Name).IsRequired();
			});
			modelBuilder.Entity<TemperatureEntry>(entitiy =>
			{
				entitiy.HasKey(te => te.Id);
				entitiy.HasOne(te => te.WaterBody).WithMany(wb => wb.TemperatureEntries).HasForeignKey(te => te.WaterBodyId).IsRequired();
			});
			modelBuilder.Entity<WaterBodyImage>(entity =>
			{
				entity.HasKey(wbi => wbi.Id);
				entity.HasOne(wbi => wbi.WaterBody).WithMany(wb => wb.Images).HasForeignKey(wbi => wbi.WaterBodyId).IsRequired();
			});
		}
		protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
		{
			configurationBuilder.Properties<DateTimeOffset>()
				.HaveConversion<DateTimeOffsetToUtcConverter>();
		}

		public override int SaveChanges()
		{
			UpdateChangeDate();
			return base.SaveChanges();
		}

		public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			UpdateChangeDate();
			return await base.SaveChangesAsync(cancellationToken);
		}

		private void UpdateChangeDate()
		{
			DateTimeOffset now = DateTime.UtcNow;
			var createdEntries = ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added).ToList();
			var changedEntries = ChangeTracker.Entries().Where(entry => entry.State == EntityState.Modified).ToList();
			createdEntries.ForEach(e =>
			{
				var prop = e.Properties.FirstOrDefault(prop => prop.Metadata.Name.Equals(nameof(ICurrentTimestamps.CreatedAt)));
				if (prop != null)
					prop.CurrentValue = now;
			});
			changedEntries.ForEach(e =>
			{
				var prop = e.Properties.FirstOrDefault(prop => prop.Metadata.Name.Equals(nameof(ICurrentTimestamps.ChangedAt)));
				if (prop != null)
					prop.CurrentValue = now;
			});
		}
		#region IEisbadenRepository
		public async Task<IReadOnlyList<WaterBody>> GetAllWaterBodiesAsync(CancellationToken cancellationToken = default)
		{
			if (WaterBodies == null)
				throw new NullReferenceException(nameof(WaterBodies));
			return await WaterBodies.AsNoTracking().Include(wb=>wb.Images).OrderBy(wb => wb.Name).ToListAsync(cancellationToken);
		}

		public async Task<IReadOnlyList<TemperatureEntry>> GetTemperatureEntriesByWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default)
		{
			if (WaterBodies == null)
				throw new NullReferenceException(nameof(WaterBodies));
			if (!await WaterBodies.AnyAsync(wb => wb.Id == waterBody.Id).ConfigureAwait(false))
				throw new ArgumentException($"WaterBody with ID {waterBody.Id} not found");
			return await Set<TemperatureEntry>()
				.Where(te => te.WaterBodyId == waterBody.Id)
				.OrderBy(te=>te.MeasureDate)
				.ToListAsync(cancellationToken);
		}
		
		public async Task<WaterBody> GetWaterBodyByIDAsync(int waterBodyId, CancellationToken cancellationToken = default)
		{
			if (!await WaterBodies.AnyAsync(wb => wb.Id == waterBodyId).ConfigureAwait(false))
				throw new ArgumentException($"WaterBody with ID {waterBodyId} not found");

			return (await WaterBodies
				.Include(wb => wb.Images)
				.Include(wb => wb.TemperatureEntries)
					.FirstOrDefaultAsync(wb => wb.Id == waterBodyId, cancellationToken))!;
		}

		public async Task<int> SaveRepositoryAsync(CancellationToken cancellationToken)
		{
			return await SaveChangesAsync(cancellationToken);
		}

		public async Task<int> SaveNewWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default)
		{
			WaterBodies.Add(waterBody);
			return await SaveChangesAsync(cancellationToken);
		}
		public async Task<int> DeleteWaterBodyAsync(WaterBody waterBody, CancellationToken cancellationToken = default)
		{
			WaterBodies.Remove(waterBody);
			return await SaveChangesAsync(cancellationToken);
		}

		public async Task<int> DeleteWaterBodyImageAsync(WaterBodyImage image, CancellationToken cancellationToken=default)
		{
			Set<WaterBodyImage>().Remove(image);
			return await SaveChangesAsync(cancellationToken);
		}
		#endregion
	}
}