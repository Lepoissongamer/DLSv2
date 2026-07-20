using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200005F RID: 95
	public class RoadLanesCondition : RoadPosMinMaxCondition
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000C965 File Offset: 0x0000AB65
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000C96D File Offset: 0x0000AB6D
		[XmlAttribute("both_directions")]
		public bool BothDirections { get; set; } = true;

		// Token: 0x0600023C RID: 572 RVA: 0x0000C978 File Offset: 0x0000AB78
		protected override bool Evaluate(ManagedVehicle veh)
		{
			int lanes = (this.BothDirections ? base.GetRoadPos(veh).TotalLanes : base.GetRoadPos(veh).LanesThisSide);
			return (base.Min == null || (float)lanes >= base.Min.Value) && (base.Max == null || (float)lanes <= base.Max.Value);
		}
	}
}
