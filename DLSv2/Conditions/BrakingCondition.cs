using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x0200007C RID: 124
	public class BrakingCondition : VehicleCondition
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DC31 File Offset: 0x0000BE31
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000DC39 File Offset: 0x0000BE39
		[XmlAttribute("status")]
		public bool Status { get; set; }

		// Token: 0x060002F5 RID: 757 RVA: 0x0000DC42 File Offset: 0x0000BE42
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.GetBrakePressure(0) > 0f == this.Status;
		}
	}
}
