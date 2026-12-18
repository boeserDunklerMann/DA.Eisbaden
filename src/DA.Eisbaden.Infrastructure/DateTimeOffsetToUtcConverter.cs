using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DA.Eisbaden.Infrastructure
{
	internal class DateTimeOffsetToUtcConverter : ValueConverter<DateTimeOffset, DateTime>
	{
		public DateTimeOffsetToUtcConverter()
		: base(
			v => v.UtcDateTime,           // In die DB (als UTC DateTime)
			v => new DateTimeOffset(v, TimeSpan.Zero) // Aus der DB (als Offset 0)
		)
		{ }
	}
}
