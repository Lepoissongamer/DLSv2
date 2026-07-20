using System;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200007F RID: 127
	public class EngineHealthCondition : BaseHealthCondition
	{
		// Token: 0x060002FD RID: 765 RVA: 0x0000DCFB File Offset: 0x0000BEFB
		protected override float GetHealth(ManagedVehicle veh)
		{
			return 100f * veh.Vehicle.EngineHealth / 1000f;
		}
	}
}
