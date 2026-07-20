using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000081 RID: 129
	public class HeadlightDamageCondition : VehicleCondition
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000DD3D File Offset: 0x0000BF3D
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000DD45 File Offset: 0x0000BF45
		[XmlAttribute("side")]
		public HeadlightDamageCondition.HeadlightDamageSide HeadlightSide { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000DD4E File Offset: 0x0000BF4E
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000DD56 File Offset: 0x0000BF56
		[XmlAttribute("damaged")]
		public bool Damaged { get; set; }

		// Token: 0x06000305 RID: 773 RVA: 0x0000DD60 File Offset: 0x0000BF60
		protected override bool Evaluate(ManagedVehicle veh)
		{
			bool isDamaged;
			switch (this.HeadlightSide)
			{
			case HeadlightDamageCondition.HeadlightDamageSide.left:
				isDamaged = veh.Vehicle.IsHeadlightDamaged(true);
				goto IL_0076;
			case HeadlightDamageCondition.HeadlightDamageSide.right:
				isDamaged = veh.Vehicle.IsHeadlightDamaged(false);
				goto IL_0076;
			case HeadlightDamageCondition.HeadlightDamageSide.both:
				isDamaged = veh.Vehicle.AreBothHeadlightsDamaged();
				goto IL_0076;
			}
			veh.Vehicle.IsHeadlightDamaged(true);
			isDamaged = veh.Vehicle.IsHeadlightDamaged(true) || veh.Vehicle.IsHeadlightDamaged(false);
			IL_0076:
			return isDamaged == this.Damaged;
		}

		// Token: 0x020000DC RID: 220
		public enum HeadlightDamageSide
		{
			// Token: 0x0400027C RID: 636
			left,
			// Token: 0x0400027D RID: 637
			right,
			// Token: 0x0400027E RID: 638
			both,
			// Token: 0x0400027F RID: 639
			either
		}
	}
}
