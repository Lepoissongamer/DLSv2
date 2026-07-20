using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000061 RID: 97
	public class OnRoadCondition : RoadPositionCondition
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CA8E File Offset: 0x0000AC8E
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CA96 File Offset: 0x0000AC96
		[XmlAttribute("on_road")]
		public bool IsOnRoad { get; set; } = true;

		// Token: 0x06000244 RID: 580 RVA: 0x0000CA9F File Offset: 0x0000AC9F
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return base.GetRoadPos(veh).InLane == this.IsOnRoad;
		}
	}
}
