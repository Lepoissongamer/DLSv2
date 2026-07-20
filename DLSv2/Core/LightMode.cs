using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Core
{
	// Token: 0x02000037 RID: 55
	public class LightMode : BaseMode
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000915E File Offset: 0x0000735E
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00009168 File Offset: 0x00007368
		[XmlArray("Sequences", IsNullable = true)]
		[XmlArrayItem("Item")]
		public SequenceItem[] Sequences
		{
			get
			{
				return this.sequences;
			}
			set
			{
				for (int i = 0; i < value.Length; i++)
				{
					SequenceItem item = value[i];
					IEnumerable<string> enumerable2;
					if (!(item.IDs == "all"))
					{
						IEnumerable<string> enumerable = item.IDs.Split(new char[] { ',' });
						enumerable2 = enumerable;
					}
					else
					{
						enumerable2 = from x in Enumerable.Range(1, EmergencyLighting.MaxLights)
							select x.ToString();
					}
					foreach (string id in enumerable2)
					{
						if (!(id == "leftHeadLight"))
						{
							if (!(id == "rightHeadLight"))
							{
								if (!(id == "leftTailLight"))
								{
									if (!(id == "rightTailLight"))
									{
										int ID;
										if (int.TryParse(id.Trim(), out ID))
										{
											if (item.IsExtended)
											{
												this.ExtendedSequences.Add(ID, item.Sequence);
											}
											else
											{
												this.StandardSequences.Add(ID, item.Sequence);
											}
										}
										else
										{
											string.Concat(new string[] { "Mode ", this.Name, " siren id ", id, " is invalid" }).ToLog(LogLevel.ERROR);
										}
									}
									else
									{
										if (this.SirenSettings == null)
										{
											this.SirenSettings = new SirenSetting();
										}
										this.SirenSettings.RightTailLightSequencer = new SequencerWrapper(item.StandardSequence);
									}
								}
								else
								{
									if (this.SirenSettings == null)
									{
										this.SirenSettings = new SirenSetting();
									}
									this.SirenSettings.LeftTailLightSequencer = new SequencerWrapper(item.StandardSequence);
								}
							}
							else
							{
								if (this.SirenSettings == null)
								{
									this.SirenSettings = new SirenSetting();
								}
								this.SirenSettings.RightHeadLightSequencer = new SequencerWrapper(item.StandardSequence);
							}
						}
						else
						{
							if (this.SirenSettings == null)
							{
								this.SirenSettings = new SirenSetting();
							}
							this.SirenSettings.LeftHeadLightSequencer = new SequencerWrapper(item.StandardSequence);
						}
					}
				}
				this.sequences = value;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000093AC File Offset: 0x000075AC
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040000DA RID: 218
		[XmlAttribute("apply_default_siren_settings")]
		public bool ApplyDefaultSirenSettings;

		// Token: 0x040000DB RID: 219
		[XmlElement("Triggers")]
		public AnyCondition Triggers = new AnyCondition();

		// Token: 0x040000DC RID: 220
		[XmlElement("Requirements")]
		public AllCondition Requirements = new AllCondition();

		// Token: 0x040000DD RID: 221
		[XmlElement("Indicators", IsNullable = true)]
		public string Indicators;

		// Token: 0x040000DE RID: 222
		[XmlArray("Extras", IsNullable = true)]
		[XmlArrayItem("Extra")]
		public List<Extra> Extra = new List<Extra>();

		// Token: 0x040000DF RID: 223
		[XmlArray("ModKits", IsNullable = true)]
		[XmlArrayItem("Kit")]
		public List<ModKit> ModKits = new List<ModKit>();

		// Token: 0x040000E0 RID: 224
		[XmlElement("Animation", IsNullable = true)]
		public Animation Animation;

		// Token: 0x040000E1 RID: 225
		[XmlArray("Paints", IsNullable = true)]
		[XmlArrayItem("Paint")]
		public List<PaintJob> PaintJobs = new List<PaintJob>();

		// Token: 0x040000E2 RID: 226
		[XmlElement("SirenSettings", IsNullable = true)]
		public SirenSetting SirenSettings;

		// Token: 0x040000E3 RID: 227
		private SequenceItem[] sequences;

		// Token: 0x040000E4 RID: 228
		[XmlIgnore]
		internal Dictionary<int, string> ExtendedSequences = new Dictionary<int, string>();

		// Token: 0x040000E5 RID: 229
		[XmlIgnore]
		internal Dictionary<int, string> StandardSequences = new Dictionary<int, string>();
	}
}
