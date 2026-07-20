using System;
using System.Collections.Generic;
using System.Linq;

namespace DLSv2.Core
{
	// Token: 0x02000054 RID: 84
	public class AnyCondition : GroupConditions
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
		public AnyCondition()
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public AnyCondition(IEnumerable<BaseCondition> conditions)
		{
			base.NestedConditions = conditions.ToList<BaseCondition>();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		public AnyCondition(params BaseCondition[] conditions)
			: this(conditions.AsEnumerable<BaseCondition>())
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		protected override bool Evaluate(ManagedVehicle veh)
		{
			using (List<BaseCondition>.Enumerator enumerator = base.NestedConditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Update(veh))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
