using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000056 RID: 86
	public class RandomCondition : VehicleCondition
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C376 File Offset: 0x0000A576
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000C37E File Offset: 0x0000A57E
		[XmlAttribute("chance")]
		public int PercentChance { get; set; }

		// Token: 0x06000207 RID: 519 RVA: 0x0000C387 File Offset: 0x0000A587
		public bool GetRandomResult()
		{
			return this.PercentChance >= MathHelper.GetRandomInteger(0, 100);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000C39C File Offset: 0x0000A59C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			bool result;
			if (!RandomCondition.cachedResults.TryGetValue(veh, out result))
			{
				result = this.GetRandomResult();
				RandomCondition.cachedResults.Add(veh, result);
			}
			return result;
		}

		// Token: 0x04000153 RID: 339
		private static Dictionary<ManagedVehicle, bool> cachedResults = new Dictionary<ManagedVehicle, bool>();
	}
}
