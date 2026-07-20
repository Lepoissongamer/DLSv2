using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000072 RID: 114
	public class EngineStateCondition : VehicleCondition
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000D648 File Offset: 0x0000B848
		protected override uint UpdateWait
		{
			get
			{
				return 10U;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000D64C File Offset: 0x0000B84C
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000D654 File Offset: 0x0000B854
		[XmlAttribute("engine_on")]
		public bool EngineOn { get; set; } = true;

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D65D File Offset: 0x0000B85D
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.IsEngineOn == this.EngineOn;
		}
	}
}
