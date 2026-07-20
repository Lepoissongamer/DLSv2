using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000075 RID: 117
	public class SpeedCondition : VehicleMinMaxCondition
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000D744 File Offset: 0x0000B944
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000D74C File Offset: 0x0000B94C
		[XmlAttribute("units")]
		public SpeedCondition.SpeedUnits Units { get; set; } = SpeedCondition.SpeedUnits.mph;

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000D755 File Offset: 0x0000B955
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000D75D File Offset: 0x0000B95D
		[XmlAttribute("inclusive")]
		public bool Inclusive { get; set; } = true;

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000D766 File Offset: 0x0000B966
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000D76E File Offset: 0x0000B96E
		[XmlAttribute("abs")]
		public bool AbsValue { get; set; } = true;

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000D777 File Offset: 0x0000B977
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000D77F File Offset: 0x0000B97F
		[XmlAttribute("round")]
		public int RoundToDecimalPlaces { get; set; } = 2;

		// Token: 0x060002C6 RID: 710 RVA: 0x0000D788 File Offset: 0x0000B988
		public float ConvertToSpecifiedUnits(float speed)
		{
			float ratio = 1f;
			switch (this.Units)
			{
			case SpeedCondition.SpeedUnits.mph:
				ratio = 2.237f;
				break;
			case SpeedCondition.SpeedUnits.kmh:
				ratio = 0.6214f;
				break;
			case SpeedCondition.SpeedUnits.ftps:
				ratio = 0.6818f;
				break;
			}
			return speed * ratio;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		protected override bool Evaluate(ManagedVehicle veh)
		{
			float speed = this.ConvertToSpecifiedUnits(veh.Vehicle.GetForwardSpeed());
			speed = (float)Math.Round((double)(this.AbsValue ? Math.Abs(speed) : speed), this.RoundToDecimalPlaces);
			bool ok = true;
			if (base.Min != null)
			{
				ok = ok && (this.Inclusive ? (speed >= base.Min.Value) : (speed > base.Min.Value));
			}
			if (base.Max != null)
			{
				ok = ok && (this.Inclusive ? (speed <= base.Max.Value) : (speed < base.Max.Value));
			}
			return ok;
		}

		// Token: 0x020000DA RID: 218
		public enum SpeedUnits
		{
			// Token: 0x04000275 RID: 629
			mps,
			// Token: 0x04000276 RID: 630
			mph,
			// Token: 0x04000277 RID: 631
			kmh,
			// Token: 0x04000278 RID: 632
			ftps
		}
	}
}
