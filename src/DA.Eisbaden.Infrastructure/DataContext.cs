using DA.Eisbaden.Abstractions;
using DA.Eisbaden.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace DA.Eisbaden.Infrastructure
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public class DataContext(string connectionString) : DbContext
	{
		public DbSet<WaterBody> WaterBodies { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			// https://stackoverflow.com/questions/74060289/mysqlconnection-open-system-invalidcastexception-object-cannot-be-cast-from-d
			// MariaDB 11+ doesnt work because of nullable PKs?
			optionsBuilder.UseMySQL(connectionString);
		}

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
				entitiy.HasOne(te => te.WaterBody).WithMany(wb => wb.TemperatureEntries);
			});
			modelBuilder.Entity<WaterBodyImage>(entity =>
			{
				entity.HasKey(wbi => wbi.Id);
				entity.HasOne(wbi => wbi.WaterBody).WithMany(wb => wb.Images);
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
	}
}