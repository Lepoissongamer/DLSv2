using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000040 RID: 64
	public abstract class BaseMode
	{
		// Token: 0x040000F9 RID: 249
		[XmlAttribute("name")]
		public string Name;

		// Token: 0x040000FA RID: 250
		[XmlElement("Yield")]
		public Yield Yield;
	}
}
