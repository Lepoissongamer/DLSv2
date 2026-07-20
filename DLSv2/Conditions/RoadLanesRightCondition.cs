using System;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200005B RID: 91
	public class RoadLanesRightCondition : RoadPosMinMaxCondition
	{
		// Token: 0x0600022C RID: 556 RVA: 0x0000C778 File Offset: 0x0000A978
		protected override bool Evaluate(ManagedVehicle veh)
		{
			int lanesRight = base.GetRoadPos(veh).LanesToRight;
			return (base.Min == null || (float)lanesRight >= base.Min.Value) && (base.Max == null || (float)lanesRight <= base.Max.Value);
		}
	}
}
