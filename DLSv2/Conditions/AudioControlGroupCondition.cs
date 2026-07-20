using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200006B RID: 107
	public class AudioControlGroupCondition : VehicleCondition
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000D0AB File Offset: 0x0000B2AB
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
		[XmlAttribute("name")]
		public string ControlGroupName { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		[XmlAttribute("active")]
		public bool GroupEnabled { get; set; } = true;

		// Token: 0x06000281 RID: 641 RVA: 0x0000D0CD File Offset: 0x0000B2CD
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.AudioControlGroups.ContainsKey(this.ControlGroupName) && veh.AudioControlGroups[this.ControlGroupName].Enabled == this.GroupEnabled;
		}
	}
}
