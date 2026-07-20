using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000032 RID: 50
	public class AudioSettings
	{
		// Token: 0x040000D0 RID: 208
		[XmlArray("AudioModes")]
		[XmlArrayItem("AudioMode")]
		public List<AudioMode> AudioModes = new List<AudioMode>();

		// Token: 0x040000D1 RID: 209
		[XmlArray("AudioControlGroups")]
		[XmlArrayItem("AudioControlGroup")]
		public List<AudioControlGroup> AudioControlGroups = new List<AudioControlGroup>();
	}
}
