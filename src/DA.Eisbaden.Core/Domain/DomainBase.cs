using DA.Eisbaden.Abstractions;
using System.ComponentModel.DataAnnotations.Schema;

namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	/// <summary>
	/// Baseclass for all domainclasses
	/// </summary>
	public abstract class DomainBase : ICurrentTimestamps
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public DateTimeOffset? CreatedAt { get; set; }
		public DateTimeOffset? ChangedAt { get; set; }
	}
}