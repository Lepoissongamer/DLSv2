using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace DLSv2.Conditions
{
	// Token: 0x02000059 RID: 89
	public abstract class RoadPosMinMaxCondition : RoadPositionCondition
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000C600 File Offset: 0x0000A800
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000C62A File Offset: 0x0000A82A
		[XmlIgnore]
		public float? Min
		{
			get
			{
				if (!this.MinValueSpecified)
				{
					return null;
				}
				return new float?(this.MinValue);
			}
			set
			{
				this.MinValueSpecified = value != null;
				if (value != null)
				{
					this.MinValue = value.Value;
					return;
				}
				this.MinValue = 0f;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C65B File Offset: 0x0000A85B
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000C663 File Offset: 0x0000A863
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MinValueSpecified { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000C66C File Offset: 0x0000A86C
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000C674 File Offset: 0x0000A874
		[XmlAttribute("min")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MinValue { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000C680 File Offset: 0x0000A880
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000C6AA File Offset: 0x0000A8AA
		[XmlIgnore]
		public float? Max
		{
			get
			{
				if (!this.MaxValueSpecified)
				{
					return null;
				}
				return new float?(this.MaxValue);
			}
			set
			{
				this.MaxValueSpecified = value != null;
				if (value != null)
				{
					this.MaxValue = value.Value;
					return;
				}
				this.MaxValue = 0f;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000C6DB File Offset: 0x0000A8DB
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000C6E3 File Offset: 0x0000A8E3
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MaxValueSpecified { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		[XmlAttribute("max")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MaxValue { get; set; }
	}
}
