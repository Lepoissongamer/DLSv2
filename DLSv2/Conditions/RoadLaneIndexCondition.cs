using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000062 RID: 98
	public class RoadLaneIndexCondition : RoadPosMinMaxCondition
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000CACC File Offset: 0x0000ACCC
		[XmlAttribute("from_left")]
		public bool FromLeft { get; set; } = true;

		// Token: 0x06000248 RID: 584 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		protected override bool Evaluate(ManagedVehicle veh)
		{
			RoadPosition roadPos = base.GetRoadPos(veh);
			int lane = roadPos.CurrentLane;
			if (!this.FromLeft)
			{
				lane = roadPos.LanesThisSide - lane + 1;
			}
			return roadPos.InLane && (base.Min == null || (float)lane >= base.Min.Value) && (base.Max == null || (float)lane <= base.Max.Value);
		}
	}
}
