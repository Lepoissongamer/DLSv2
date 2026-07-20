using System;
using System.Collections.Generic;
using System.Linq;

namespace DLSv2.Core
{
	// Token: 0x02000053 RID: 83
	public class AllCondition : GroupConditions
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x0000C12B File Offset: 0x0000A32B
		public AllCondition()
		{
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000C133 File Offset: 0x0000A333
		public AllCondition(IEnumerable<BaseCondition> conditions)
		{
			base.NestedConditions = conditions.ToList<BaseCondition>();
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000C147 File Offset: 0x0000A347
		public AllCondition(params BaseCondition[] conditions)
			: this(conditions.AsEnumerable<BaseCondition>())
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000C158 File Offset: 0x0000A358
		protected override bool Evaluate(ManagedVehicle veh)
		{
			bool ok = true;
			foreach (BaseCondition condition in base.NestedConditions)
			{
				ok = ok && condition.Update(veh);
			}
			return ok;
		}
	}
}
