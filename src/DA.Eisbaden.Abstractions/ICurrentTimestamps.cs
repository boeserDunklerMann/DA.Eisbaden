namespace DA.Eisbaden.Abstractions
{
	/// <ChangeLog>
/// <Create Datum="18.12.2026" Entwickler="DA" />
/// </ChangeLog>
	public interface ICurrentTimestamps
	{
		public DateTimeOffset? CreatedAt { get; set; }
		public DateTimeOffset? ChangedAt { get; set; }
	}
}
