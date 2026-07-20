using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x0200005D RID: 93
	public class RoadMedianCondition : RoadPosMinMaxCondition
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000C88E File Offset: 0x0000AA8E
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000C896 File Offset: 0x0000AA96
		[XmlAttribute("in_median")]
		public bool IsInMedian { get; set; } = true;

		// Token: 0x06000234 RID: 564 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		protected override bool Evaluate(ManagedVehicle veh)
		{
			RoadPosition roadPos = base.GetRoadPos(veh);
			if (roadPos.InMedian && this.IsInMedian)
			{
				return (base.Min == null || roadPos.DistFromLanes >= base.Min.Value) && (base.Max == null || roadPos.DistFromLanes <= base.Max.Value);
			}
			return roadPos.InMedian == this.IsInMedian;
		}
	}
}
