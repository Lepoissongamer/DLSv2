using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200006E RID: 110
	public class LightModeCondition : VehicleCondition
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000D248 File Offset: 0x0000B448
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000D250 File Offset: 0x0000B450
		[XmlAttribute("name")]
		public string LightModeName { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000D259 File Offset: 0x0000B459
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000D261 File Offset: 0x0000B461
		[XmlAttribute("active")]
		public bool ModeEnabled { get; set; } = true;

		// Token: 0x06000295 RID: 661 RVA: 0x0000D26A File Offset: 0x0000B46A
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.LightModes.ContainsKey(this.LightModeName) && veh.LightModes[this.LightModeName].Enabled == this.ModeEnabled;
		}
	}
}
