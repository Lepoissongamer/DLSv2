using System;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200007D RID: 125
	public abstract class BaseHealthCondition : VehicleMinMaxCondition
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000DC67 File Offset: 0x0000BE67
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x060002F8 RID: 760
		protected abstract float GetHealth(ManagedVehicle veh);

		// Token: 0x060002F9 RID: 761 RVA: 0x0000DC6C File Offset: 0x0000BE6C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			float health = this.GetHealth(veh);
			return (base.Min == null || health >= base.Min.Value) && (base.Max == null || health <= base.Max.Value);
		}
	}
}
