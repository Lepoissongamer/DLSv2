using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200003C RID: 60
	public class PaintJob
	{
		// Token: 0x040000F4 RID: 244
		[XmlAttribute("slot")]
		public int PaintSlot;

		// Token: 0x040000F5 RID: 245
		[XmlAttribute("color")]
		public int ColorCode;
	}
}
