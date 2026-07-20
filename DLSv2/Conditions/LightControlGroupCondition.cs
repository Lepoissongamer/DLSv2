using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200006D RID: 109
	public class LightControlGroupCondition : VehicleCondition
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000D177 File Offset: 0x0000B377
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000D17F File Offset: 0x0000B37F
		[XmlAttribute("name")]
		public string ControlGroupName { get; set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000D188 File Offset: 0x0000B388
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000D190 File Offset: 0x0000B390
		[XmlAttribute("active")]
		public bool GroupEnabled { get; set; } = true;

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000D199 File Offset: 0x0000B399
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000D1A1 File Offset: 0x0000B3A1
		[XmlAttribute("any_mode")]
		public bool AnyModeInGroup { get; set; } = true;

		// Token: 0x0600028F RID: 655 RVA: 0x0000D1AC File Offset: 0x0000B3AC
		protected override bool Evaluate(ManagedVehicle veh)
		{
			if (!veh.LightControlGroups.ContainsKey(this.ControlGroupName))
			{
				return false;
			}
			LightControlGroupInstance cg = veh.LightControlGroups[this.ControlGroupName];
			if (!this.AnyModeInGroup)
			{
				return cg.Enabled == this.GroupEnabled;
			}
			return cg.BaseControlGroup.Modes.Any((LightModeSelection selection) => selection.Modes.Any((string modeName) => veh.LightModes[modeName].Enabled)) == this.GroupEnabled;
		}
	}
}
