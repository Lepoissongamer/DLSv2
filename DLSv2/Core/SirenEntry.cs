using System;
using System.Drawing;
using System.Linq;
using System.Xml.Serialization;
using Rage;

namespace DLSv2.Core
{
	// Token: 0x0200004C RID: 76
	public class SirenEntry
	{
		// Token: 0x0600019D RID: 413 RVA: 0x0000BB11 File Offset: 0x00009D11
		public SirenEntry()
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000BB46 File Offset: 0x00009D46
		public SirenEntry(params int[] IDs)
		{
			this.sirenIDs = IDs;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000BB82 File Offset: 0x00009D82
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000BB94 File Offset: 0x00009D94
		[XmlAttribute("id")]
		public string IDs
		{
			get
			{
				return string.Join<int>(",", this.sirenIDs);
			}
			set
			{
				if (value == "all")
				{
					this.sirenIDs = Enumerable.Range(1, EmergencyLighting.MaxLights).ToArray<int>();
					return;
				}
				this.sirenIDs = (from x in value.Split(new char[] { ',' })
					select int.Parse(x.Trim())).ToArray<int>();
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000BC05 File Offset: 0x00009E05
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000BC0D File Offset: 0x00009E0D
		[XmlIgnore]
		public int[] sirenIDs { get; set; } = new int[0];

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000BC16 File Offset: 0x00009E16
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000BC1E File Offset: 0x00009E1E
		[XmlElement("rotation", IsNullable = true)]
		public LightDetailEntry Rotation { get; set; } = new LightDetailEntry();

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000BC27 File Offset: 0x00009E27
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000BC2F File Offset: 0x00009E2F
		[XmlElement("flashiness", IsNullable = true)]
		public LightDetailEntry Flashiness { get; set; } = new LightDetailEntry();

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000BC38 File Offset: 0x00009E38
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000BC40 File Offset: 0x00009E40
		[XmlElement("corona", IsNullable = true)]
		public CoronaEntry Corona { get; set; } = new CoronaEntry();

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000BC49 File Offset: 0x00009E49
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000BC51 File Offset: 0x00009E51
		[XmlIgnore]
		public Color? LightColor { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000BC5C File Offset: 0x00009E5C
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000BCBF File Offset: 0x00009EBF
		[XmlElement("color", IsNullable = true)]
		public ValueItem<string> ColorString
		{
			get
			{
				Color? color = this.LightColor;
				string text;
				if (color == null)
				{
					text = null;
				}
				else
				{
					string text2 = "0x{0:X8}";
					color = this.LightColor;
					text = string.Format(text2, (color != null) ? new int?(color.GetValueOrDefault().ToArgb()) : null);
				}
				return text;
			}
			set
			{
				this.LightColor = new Color?(Color.FromArgb(Convert.ToInt32(value, 16)));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000BCDE File Offset: 0x00009EDE
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		[XmlElement("intensity", IsNullable = true)]
		public ValueItem<float> Intensity { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000BCEF File Offset: 0x00009EEF
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000BCF7 File Offset: 0x00009EF7
		[XmlElement("lightGroup", IsNullable = true)]
		public ValueItem<byte> LightGroup { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000BD00 File Offset: 0x00009F00
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000BD08 File Offset: 0x00009F08
		[XmlElement("rotate", IsNullable = true)]
		public ValueItem<bool> Rotate { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000BD11 File Offset: 0x00009F11
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000BD19 File Offset: 0x00009F19
		[XmlElement("scale", IsNullable = true)]
		public ValueItem<bool> Scale { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000BD22 File Offset: 0x00009F22
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000BD2A File Offset: 0x00009F2A
		[XmlElement("scaleFactor", IsNullable = true)]
		public ValueItem<byte> ScaleFactor { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000BD33 File Offset: 0x00009F33
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000BD3B File Offset: 0x00009F3B
		[XmlElement("flash", IsNullable = true)]
		public ValueItem<bool> Flash { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000BD44 File Offset: 0x00009F44
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000BD4C File Offset: 0x00009F4C
		[XmlElement("light", IsNullable = true)]
		public ValueItem<bool> Light { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000BD55 File Offset: 0x00009F55
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000BD5D File Offset: 0x00009F5D
		[XmlElement("spotLight", IsNullable = true)]
		public ValueItem<bool> SpotLight { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000BD66 File Offset: 0x00009F66
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000BD6E File Offset: 0x00009F6E
		[XmlElement("castShadows", IsNullable = true)]
		public ValueItem<bool> CastShadows { get; set; }
	}
}
