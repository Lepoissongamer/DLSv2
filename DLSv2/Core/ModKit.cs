using System;
using System.Xml.Serialization;
using DLSv2.Utils;

namespace DLSv2.Core
{
	// Token: 0x0200003A RID: 58
	public class ModKit
	{
		// Token: 0x040000E9 RID: 233
		[XmlAttribute("type")]
		public ModKitType Type;

		// Token: 0x040000EA RID: 234
		[XmlAttribute("index")]
		public int Index;
	}
}
