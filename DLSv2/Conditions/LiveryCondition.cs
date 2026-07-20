using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000077 RID: 119
	public class LiveryCondition : VehicleCondition
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000DA89 File Offset: 0x0000BC89
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000DA91 File Offset: 0x0000BC91
		[XmlAttribute("id")]
		public int LiveryId { get; set; }

		// Token: 0x060002D9 RID: 729 RVA: 0x0000DA9A File Offset: 0x0000BC9A
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.GetLivery() == this.LiveryId;
		}
	}
}
