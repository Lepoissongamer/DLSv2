using System;

namespace DLSv2.Core
{
	// Token: 0x0200002D RID: 45
	public abstract class GlobalCondition : InstanceCondition<GlobalCondition, BaseCondition.ConditionInstance>
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00008F94 File Offset: 0x00007194
		protected override GlobalCondition GetKey(ManagedVehicle veh)
		{
			return this;
		}

		// Token: 0x0600010D RID: 269
		protected abstract bool Evaluate();

		// Token: 0x0600010E RID: 270 RVA: 0x00008F97 File Offset: 0x00007197
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return this.Evaluate();
		}
	}
}
