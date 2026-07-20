using System;
using System.Runtime.CompilerServices;

namespace DLSv2.Core
{
	// Token: 0x0200002E RID: 46
	public abstract class VehicleCondition<TInstance> : InstanceCondition<ValueTuple<ManagedVehicle, VehicleCondition<TInstance>>, TInstance> where TInstance : BaseCondition.ConditionInstance, new()
	{
		// Token: 0x06000110 RID: 272 RVA: 0x00008FA7 File Offset: 0x000071A7
		protected override ValueTuple<ManagedVehicle, VehicleCondition<TInstance>> GetKey(ManagedVehicle veh)
		{
			return new ValueTuple<ManagedVehicle, VehicleCondition<TInstance>>(veh, this);
		}
	}
}
