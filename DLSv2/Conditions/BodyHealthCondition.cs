using System;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200007E RID: 126
	public class BodyHealthCondition : BaseHealthCondition
	{
		// Token: 0x060002FB RID: 763 RVA: 0x0000DCD2 File Offset: 0x0000BED2
		protected override float GetHealth(ManagedVehicle veh)
		{
			return 100f * (float)veh.Vehicle.Health / (float)veh.Vehicle.MaxHealth;
		}
	}
}
