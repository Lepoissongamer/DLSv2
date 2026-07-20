using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000039 RID: 57
	public class Extra
	{
		// Token: 0x040000E7 RID: 231
		[XmlAttribute("id")]
		public int ID;

		// Token: 0x040000E8 RID: 232
		[XmlAttribute("enabled")]
		public bool Enabled;
	}
}
