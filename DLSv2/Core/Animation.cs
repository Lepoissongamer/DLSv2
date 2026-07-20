using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200003B RID: 59
	public class Animation
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000942C File Offset: 0x0000762C
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00009456 File Offset: 0x00007656
		[XmlIgnore]
		public float? Speed
		{
			get
			{
				if (!this.SpeedValueSpecified)
				{
					return null;
				}
				return new float?(this.SpeedValue);
			}
			set
			{
				this.SpeedValueSpecified = value != null;
				if (value != null)
				{
					this.SpeedValue = value.Value;
					return;
				}
				this.SpeedValue = 0f;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00009487 File Offset: 0x00007687
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000948F File Offset: 0x0000768F
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool SpeedValueSpecified { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00009498 File Offset: 0x00007698
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000094A0 File Offset: 0x000076A0
		[XmlAttribute("speed")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float SpeedValue { get; set; }

		// Token: 0x040000EB RID: 235
		[XmlElement("Dict")]
		public string AnimDict;

		// Token: 0x040000EC RID: 236
		[XmlElement("Name")]
		public string AnimName;

		// Token: 0x040000ED RID: 237
		[XmlAttribute("blend")]
		public float BlendDelta = 4f;

		// Token: 0x040000EE RID: 238
		[XmlAttribute("loop")]
		public bool Loop = true;

		// Token: 0x040000EF RID: 239
		[XmlAttribute("stay_in_last_frame")]
		public bool StayInLastFrame = true;

		// Token: 0x040000F0 RID: 240
		[XmlAttribute("start_at")]
		public float StartPhase;

		// Token: 0x040000F1 RID: 241
		[XmlAttribute("flags")]
		public int Flags;
	}
}
