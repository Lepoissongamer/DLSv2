using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000073 RID: 115
	public class IndicatorLightsCondition : VehicleCondition
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000D681 File Offset: 0x0000B881
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000D689 File Offset: 0x0000B889
		[XmlAttribute("status")]
		public VehicleIndicatorLightsStatus DesiredStatus { get; set; }

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D692 File Offset: 0x0000B892
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.GetIndicatorStatus() == this.DesiredStatus;
		}
	}
}
