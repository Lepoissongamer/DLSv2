using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000069 RID: 105
	public class VehicleOwnerCondition : VehicleCondition
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000D04B File Offset: 0x0000B24B
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000D053 File Offset: 0x0000B253
		[XmlAttribute("is_player_vehicle")]
		public bool IsPlayerVehicle { get; set; }

		// Token: 0x06000276 RID: 630 RVA: 0x0000D05C File Offset: 0x0000B25C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.IsPlayerVehicle() == this.IsPlayerVehicle;
		}
	}
}
