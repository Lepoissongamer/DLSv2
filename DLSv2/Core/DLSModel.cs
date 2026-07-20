using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000031 RID: 49
	[XmlRoot("Model")]
	public class DLSModel
	{
		// Token: 0x040000C8 RID: 200
		[XmlAttribute("vehicles")]
		public string Vehicles;

		// Token: 0x040000C9 RID: 201
		[XmlElement("Audio", IsNullable = true)]
		public AudioSettings AudioSettings = new AudioSettings();

		// Token: 0x040000CA RID: 202
		[XmlElement("PatternSync")]
		public string SyncGroup;

		// Token: 0x040000CB RID: 203
		[XmlElement("SpeedDrift")]
		public float DriftRange;

		// Token: 0x040000CC RID: 204
		[XmlElement("DefaultMode")]
		public string DefaultModeName;

		// Token: 0x040000CD RID: 205
		[XmlIgnore]
		public LightMode DefaultMode;

		// Token: 0x040000CE RID: 206
		[XmlArray("Modes")]
		[XmlArrayItem("Mode")]
		public List<LightMode> Modes = new List<LightMode>();

		// Token: 0x040000CF RID: 207
		[XmlArray("ControlGroups")]
		[XmlArrayItem("ControlGroup")]
		public List<LightControlGroup> ControlGroups = new List<LightControlGroup>();
	}
}
