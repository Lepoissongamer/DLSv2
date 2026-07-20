using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200006A RID: 106
	public class AtTrafficLightCondition : VehicleCondition
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000D079 File Offset: 0x0000B279
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000D07D File Offset: 0x0000B27D
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0000D085 File Offset: 0x0000B285
		[XmlAttribute("stopped_at_light")]
		public bool IsAtTrafficLight { get; set; }

		// Token: 0x0600027B RID: 635 RVA: 0x0000D08E File Offset: 0x0000B28E
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.IsStoppedAtTrafficLights == this.IsAtTrafficLight;
		}
	}
}
