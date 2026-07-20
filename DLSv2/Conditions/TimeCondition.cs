using System;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x0200006F RID: 111
	public class TimeCondition : GlobalCondition
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000D2AE File Offset: 0x0000B4AE
		protected override uint UpdateWait
		{
			get
			{
				return 1000U;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		[XmlAttribute("start")]
		public string Start
		{
			get
			{
				return this.StartTime.ToString("hh\\:mm");
			}
			set
			{
				this.StartTime = TimeSpan.Parse(value);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000D308 File Offset: 0x0000B508
		[XmlAttribute("end")]
		public string End
		{
			get
			{
				return this.EndTime.ToString("hh\\:mm");
			}
			set
			{
				this.EndTime = TimeSpan.Parse(value);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000D316 File Offset: 0x0000B516
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000D31E File Offset: 0x0000B51E
		[XmlIgnore]
		public TimeSpan StartTime { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000D327 File Offset: 0x0000B527
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000D32F File Offset: 0x0000B52F
		[XmlIgnore]
		public TimeSpan EndTime { get; set; }

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D338 File Offset: 0x0000B538
		protected override bool Evaluate()
		{
			TimeSpan time = World.TimeOfDay;
			if (this.EndTime > this.StartTime)
			{
				return time >= this.StartTime && time <= this.EndTime;
			}
			return time >= this.StartTime || time <= this.EndTime;
		}
	}
}
