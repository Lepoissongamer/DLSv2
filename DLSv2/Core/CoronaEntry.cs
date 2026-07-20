using System;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200004D RID: 77
	public class CoronaEntry
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000BD77 File Offset: 0x00009F77
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000BD7F File Offset: 0x00009F7F
		[XmlElement("intensity", IsNullable = true)]
		public ValueItem<float> CoronaIntensity { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000BD88 File Offset: 0x00009F88
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000BD90 File Offset: 0x00009F90
		[XmlElement("size", IsNullable = true)]
		public ValueItem<float> CoronaSize { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000BD99 File Offset: 0x00009F99
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000BDA1 File Offset: 0x00009FA1
		[XmlElement("pull", IsNullable = true)]
		public ValueItem<float> CoronaPull { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000BDAA File Offset: 0x00009FAA
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000BDB2 File Offset: 0x00009FB2
		[XmlElement("faceCamera", IsNullable = true)]
		public ValueItem<bool> CoronaFaceCamera { get; set; }
	}
}
