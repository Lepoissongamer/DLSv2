using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000083 RID: 131
	public class AnimEventCondition : VehicleCondition
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000DEAA File Offset: 0x0000C0AA
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000DEB2 File Offset: 0x0000C0B2
		[XmlAttribute("event")]
		public string EventName { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000DEBB File Offset: 0x0000C0BB
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0000DEC3 File Offset: 0x0000C0C3
		[XmlAttribute("active")]
		public bool Active { get; set; } = true;

		// Token: 0x06000312 RID: 786 RVA: 0x0000DECC File Offset: 0x0000C0CC
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.IsAnimEventActive(this.EventName) == this.Active;
		}
	}
}
