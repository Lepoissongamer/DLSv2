using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000041 RID: 65
	public abstract class BaseModeSelection
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000959E File Offset: 0x0000779E
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000095B0 File Offset: 0x000077B0
		[XmlText]
		public string ModesRaw
		{
			get
			{
				return string.Join(",", this.Modes);
			}
			set
			{
				this.Modes = (from s in value.Split(new char[] { ',' })
					select s.Trim()).ToList<string>();
			}
		}

		// Token: 0x040000FB RID: 251
		[XmlAttribute("toggle")]
		public string Toggle;

		// Token: 0x040000FC RID: 252
		[XmlIgnore]
		public List<string> Modes;
	}
}
