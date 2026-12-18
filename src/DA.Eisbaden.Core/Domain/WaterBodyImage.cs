using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DA.Eisbaden.Core.Domain
{
	/// <ChangeLog>
	/// <Create Datum="18.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public class WaterBodyImage : DomainBase
	{
		public byte[]? Image { get; set; }
		/// <summary>
		/// Fremdschlüssel auf <see cref="WaterBody"/>. Wird nicht serialisiert: die Zuordnung ergibt sich aus der Route.
		/// </summary>
		[JsonIgnore]
		public int WaterBodyId { get; set; }
		[JsonIgnore]
		public virtual WaterBody? WaterBody { get; set; }
	}
}