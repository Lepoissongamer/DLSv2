using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000030 RID: 48
	public abstract class VehicleMinMaxCondition : VehicleCondition
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00008FC0 File Offset: 0x000071C0
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00008FEA File Offset: 0x000071EA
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000901B File Offset: 0x0000721B
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00009023 File Offset: 0x00007223
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MinValueSpecified { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000902C File Offset: 0x0000722C
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00009034 File Offset: 0x00007234
		[XmlAttribute("min")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MinValue { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00009040 File Offset: 0x00007240
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000906A File Offset: 0x0000726A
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000909B File Offset: 0x0000729B
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000090A3 File Offset: 0x000072A3
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MaxValueSpecified { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000090AC File Offset: 0x000072AC
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000090B4 File Offset: 0x000072B4
		[XmlAttribute("max")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MaxValue { get; set; }
	}
}
