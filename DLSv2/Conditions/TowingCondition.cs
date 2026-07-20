using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000078 RID: 120
	public class TowingCondition : VehicleCondition
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000DAB7 File Offset: 0x0000BCB7
		protected override uint UpdateWait
		{
			get
			{
				return 10U;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000DABB File Offset: 0x0000BCBB
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000DAC3 File Offset: 0x0000BCC3
		[XmlAttribute("attached")]
		public bool IsTowing { get; set; } = true;

		// Token: 0x060002DE RID: 734 RVA: 0x0000DACC File Offset: 0x0000BCCC
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.TowedVehicle.Exists() == this.IsTowing;
		}
	}
}
