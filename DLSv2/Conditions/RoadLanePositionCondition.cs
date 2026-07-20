using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000060 RID: 96
	public class RoadLanePositionCondition : RoadPosMinMaxCondition
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000CA02 File Offset: 0x0000AC02
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000CA0A File Offset: 0x0000AC0A
		[XmlAttribute("abs")]
		public bool AbsValue { get; set; }

		// Token: 0x06000240 RID: 576 RVA: 0x0000CA14 File Offset: 0x0000AC14
		protected override bool Evaluate(ManagedVehicle veh)
		{
			float pos = base.GetRoadPos(veh).PosInLane;
			if (this.AbsValue)
			{
				pos = Math.Abs(pos);
			}
			return (base.Min == null || pos >= base.Min.Value) && (base.Max == null || pos <= base.Max.Value);
		}
	}
}
