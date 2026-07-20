using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000082 RID: 130
	public class BumperDamageCondition : VehicleCondition
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
		// (set) Token: 0x06000309 RID: 777 RVA: 0x0000DE00 File Offset: 0x0000C000
		[XmlAttribute("bumper")]
		public BumperDamageCondition.BumperDamageEnd Bumper { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000DE09 File Offset: 0x0000C009
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000DE11 File Offset: 0x0000C011
		[XmlAttribute("condition")]
		public BumperDamageCondition.BumperDamageState Condition { get; set; }

		// Token: 0x0600030C RID: 780 RVA: 0x0000DE1C File Offset: 0x0000C01C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			bool checkFullyBroken = this.Condition == BumperDamageCondition.BumperDamageState.broken;
			bool shouldBeBroken = this.Condition > BumperDamageCondition.BumperDamageState.ok;
			bool frontMatch = this.Bumper != BumperDamageCondition.BumperDamageEnd.rear && veh.Vehicle.IsBumperBroken(true, checkFullyBroken) == shouldBeBroken;
			bool backMatch = this.Bumper != BumperDamageCondition.BumperDamageEnd.front && veh.Vehicle.IsBumperBroken(false, checkFullyBroken) == shouldBeBroken;
			switch (this.Bumper)
			{
			case BumperDamageCondition.BumperDamageEnd.front:
				return frontMatch;
			case BumperDamageCondition.BumperDamageEnd.rear:
				return backMatch;
			case BumperDamageCondition.BumperDamageEnd.both:
				return frontMatch && backMatch;
			}
			return frontMatch || backMatch;
		}

		// Token: 0x020000DD RID: 221
		public enum BumperDamageEnd
		{
			// Token: 0x04000281 RID: 641
			front,
			// Token: 0x04000282 RID: 642
			rear,
			// Token: 0x04000283 RID: 643
			both,
			// Token: 0x04000284 RID: 644
			either
		}

		// Token: 0x020000DE RID: 222
		public enum BumperDamageState
		{
			// Token: 0x04000286 RID: 646
			ok,
			// Token: 0x04000287 RID: 647
			loose,
			// Token: 0x04000288 RID: 648
			broken
		}
	}
}
