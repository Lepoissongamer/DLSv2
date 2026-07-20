using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200006C RID: 108
	public class AudioModeCondition : VehicleCondition
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000D111 File Offset: 0x0000B311
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000D119 File Offset: 0x0000B319
		[XmlAttribute("name")]
		public string AudioModeName { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000D122 File Offset: 0x0000B322
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000D12A File Offset: 0x0000B32A
		[XmlAttribute("active")]
		public bool ModeEnabled { get; set; } = true;

		// Token: 0x06000287 RID: 647 RVA: 0x0000D133 File Offset: 0x0000B333
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.AudioModes.ContainsKey(this.AudioModeName) && veh.AudioModes[this.AudioModeName].Enabled == this.ModeEnabled;
		}
	}
}
