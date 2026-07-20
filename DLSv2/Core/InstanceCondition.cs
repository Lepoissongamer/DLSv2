using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200002C RID: 44
	public abstract class InstanceCondition<TConditionKey, TConditionVal> : BaseCondition where TConditionVal : BaseCondition.ConditionInstance, new()
	{
		// Token: 0x06000108 RID: 264
		protected abstract TConditionKey GetKey(ManagedVehicle veh);

		// Token: 0x06000109 RID: 265 RVA: 0x00008F34 File Offset: 0x00007134
		public override BaseCondition.ConditionInstance GetInstance(ManagedVehicle mv)
		{
			TConditionVal instance;
			if (!InstanceCondition<TConditionKey, TConditionVal>.instances.TryGetValue(this.GetKey(mv), out instance))
			{
				TConditionVal tconditionVal = new TConditionVal();
				tconditionVal.Condition = this;
				instance = tconditionVal;
				InstanceCondition<TConditionKey, TConditionVal>.instances.Add(this.GetKey(mv), instance);
			}
			return instance;
		}

		// Token: 0x040000C3 RID: 195
		[XmlIgnore]
		protected static Dictionary<TConditionKey, TConditionVal> instances = new Dictionary<TConditionKey, TConditionVal>();
	}
}
