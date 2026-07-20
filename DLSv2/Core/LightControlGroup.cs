using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200003E RID: 62
	public class LightControlGroup : BaseControlGroup<LightModeSelection>
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0000956A File Offset: 0x0000776A
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00009572 File Offset: 0x00007772
		[XmlArray("Modes")]
		[XmlArrayItem("Mode")]
		public override List<LightModeSelection> Modes { get; set; } = new List<LightModeSelection>();
	}
}
