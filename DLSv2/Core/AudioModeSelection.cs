using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000036 RID: 54
	public class AudioModeSelection : BaseModeSelection
	{
		// Token: 0x040000D9 RID: 217
		[XmlAttribute("hold")]
		public string Hold;
	}
}
