using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000033 RID: 51
	public class AudioMode : BaseMode
	{
		// Token: 0x040000D2 RID: 210
		[XmlElement("Sound")]
		public Sound Sound;

		// Token: 0x040000D3 RID: 211
		[XmlElement("Triggers")]
		public AnyCondition Triggers = new AnyCondition();

		// Token: 0x040000D4 RID: 212
		[XmlElement("Requirements")]
		public AllCondition Requirements = new AllCondition();
	}
}
