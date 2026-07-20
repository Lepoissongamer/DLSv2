using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000034 RID: 52
	public class Sound
	{
		// Token: 0x040000D5 RID: 213
		[XmlAttribute("soundbank")]
		public string SoundBank;

		// Token: 0x040000D6 RID: 214
		[XmlAttribute("soundset")]
		public string SoundSet;

		// Token: 0x040000D7 RID: 215
		[XmlText]
		public string ScriptName;
	}
}
