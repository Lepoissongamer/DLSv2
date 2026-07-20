using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000035 RID: 53
	public class AudioControlGroup : BaseControlGroup<AudioModeSelection>
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00009132 File Offset: 0x00007332
		// (set) Token: 0x06000125 RID: 293 RVA: 0x0000913A File Offset: 0x0000733A
		[XmlArray("AudioModes")]
		[XmlArrayItem("AudioMode")]
		public override List<AudioModeSelection> Modes { get; set; } = new List<AudioModeSelection>();
	}
}
