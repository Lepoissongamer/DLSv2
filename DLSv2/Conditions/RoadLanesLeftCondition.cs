using System;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200005A RID: 90
	public class RoadLanesLeftCondition : RoadPosMinMaxCondition
	{
		// Token: 0x0600022A RID: 554 RVA: 0x0000C708 File Offset: 0x0000A908
		protected override bool Evaluate(ManagedVehicle veh)
		{
			int lanesLeft = base.GetRoadPos(veh).LanesToLeft;
			return (base.Min == null || (float)lanesLeft >= base.Min.Value) && (base.Max == null || (float)lanesLeft <= base.Max.Value);
		}
	}
}
