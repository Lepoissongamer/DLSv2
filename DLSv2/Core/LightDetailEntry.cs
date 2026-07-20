using System;
using System.Xml.Serialization;
using Rage;

namespace DLSv2.Core
{
	// Token: 0x0200004E RID: 78
	public class LightDetailEntry
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000BDC3 File Offset: 0x00009FC3
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000BDCB File Offset: 0x00009FCB
		[XmlElement("delta", IsNullable = true)]
		public ValueItem<float> DeltaRad { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000BDD4 File Offset: 0x00009FD4
		// (set) Token: 0x060001CB RID: 459 RVA: 0x0000BE08 File Offset: 0x0000A008
		[XmlIgnore]
		public float? DeltaDeg
		{
			get
			{
				if (this.DeltaRad != null)
				{
					return new float?(MathHelper.ConvertRadiansToDegrees(this.DeltaRad));
				}
				return null;
			}
			set
			{
				float? num = ((value != null) ? new float?(MathHelper.ConvertDegreesToRadians(value.Value)) : null);
				this.DeltaRad = ((num != null) ? num.GetValueOrDefault() : null);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000BE59 File Offset: 0x0000A059
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000BE61 File Offset: 0x0000A061
		[XmlElement("start", IsNullable = true)]
		public ValueItem<float> StartRad { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000BE6C File Offset: 0x0000A06C
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		[XmlIgnore]
		public float? StartDeg
		{
			get
			{
				if (this.StartRad != null)
				{
					return new float?(MathHelper.ConvertRadiansToDegrees(this.StartRad));
				}
				return null;
			}
			set
			{
				float? num = ((value != null) ? new float?(MathHelper.ConvertDegreesToRadians(value.Value)) : null);
				this.StartRad = ((num != null) ? num.GetValueOrDefault() : null);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000BEF1 File Offset: 0x0000A0F1
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000BEF9 File Offset: 0x0000A0F9
		[XmlElement("speed", IsNullable = true)]
		public ValueItem<float> Speed { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000BF02 File Offset: 0x0000A102
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000BF0A File Offset: 0x0000A10A
		[XmlElement("sequencer", IsNullable = true)]
		public Sequencer Sequence { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000BF13 File Offset: 0x0000A113
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000BF1B File Offset: 0x0000A11B
		[XmlElement("multiples", IsNullable = true)]
		public ValueItem<byte> Multiples { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000BF24 File Offset: 0x0000A124
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000BF2C File Offset: 0x0000A12C
		[XmlElement("direction", IsNullable = true)]
		public ValueItem<bool> Direction { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000BF35 File Offset: 0x0000A135
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000BF3D File Offset: 0x0000A13D
		[XmlElement("syncToBpm", IsNullable = true)]
		public ValueItem<bool> SyncToBPM { get; set; }
	}
}
