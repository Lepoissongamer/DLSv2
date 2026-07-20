using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x0200005C RID: 92
	public class RoadShoulderCondition : RoadPosMinMaxCondition
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000C7E5 File Offset: 0x0000A9E5
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000C7ED File Offset: 0x0000A9ED
		[XmlAttribute("on_shoulder")]
		public bool IsOnShoulder { get; set; } = true;

		// Token: 0x06000230 RID: 560 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
		protected override bool Evaluate(ManagedVehicle veh)
		{
			RoadPosition roadPos = base.GetRoadPos(veh);
			if (roadPos.InShoulder && this.IsOnShoulder)
			{
				return (base.Min == null || roadPos.DistFromLanes >= base.Min.Value) && (base.Max == null || roadPos.DistFromLanes <= base.Max.Value);
			}
			return roadPos.InShoulder == this.IsOnShoulder;
		}
	}
}
