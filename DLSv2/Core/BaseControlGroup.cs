using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000042 RID: 66
	public abstract class BaseControlGroup<T> where T : BaseModeSelection
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000144 RID: 324
		// (set) Token: 0x06000145 RID: 325
		[XmlIgnore]
		public abstract List<T> Modes { get; set; }

		// Token: 0x040000FD RID: 253
		[XmlAttribute("name")]
		public string Name;

		// Token: 0x040000FE RID: 254
		[XmlAttribute("cycle")]
		public string Cycle;

		// Token: 0x040000FF RID: 255
		[XmlAttribute("rev_cycle")]
		public string ReverseCycle;

		// Token: 0x04000100 RID: 256
		[XmlAttribute("toggle")]
		public string Toggle;

		// Token: 0x04000101 RID: 257
		[XmlAttribute("exclusive")]
		public bool Exclusive = true;
	}
}
