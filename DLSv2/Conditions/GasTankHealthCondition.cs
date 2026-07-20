using System;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000080 RID: 128
	public class GasTankHealthCondition : BaseHealthCondition
	{
		// Token: 0x060002FF RID: 767 RVA: 0x0000DD1C File Offset: 0x0000BF1C
		protected override float GetHealth(ManagedVehicle veh)
		{
			return 100f * veh.Vehicle.GetPetrolTankHealth() / 1000f;
		}
	}
}
