using System;
using System.Collections.Generic;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000058 RID: 88
	public abstract class RoadPositionCondition : VehicleCondition
	{
		// Token: 0x0600021A RID: 538 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
		private protected RoadPosition GetRoadPos(ManagedVehicle veh)
		{
			RoadPosition roadPos;
			if (!RoadPositionCondition.cachedRoadPositions.TryGetValue(veh, out roadPos))
			{
				roadPos = new RoadPosition(veh.Vehicle);
				RoadPositionCondition.cachedRoadPositions.Add(veh, roadPos);
			}
			roadPos.Process();
			return roadPos;
		}

		// Token: 0x0400015B RID: 347
		private static Dictionary<ManagedVehicle, RoadPosition> cachedRoadPositions = new Dictionary<ManagedVehicle, RoadPosition>();
	}
}
