using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x0200007A RID: 122
	public class ExtraCondition : VehicleCondition
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000DB92 File Offset: 0x0000BD92
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000DB9A File Offset: 0x0000BD9A
		[XmlAttribute("id")]
		public int ExtraID { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000DBA3 File Offset: 0x0000BDA3
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000DBAB File Offset: 0x0000BDAB
		[XmlAttribute("enabled")]
		public bool Enabled { get; set; }

		// Token: 0x060002EB RID: 747 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.HasExtra(this.ExtraID) && veh.Vehicle.IsExtraEnabled(this.ExtraID) == this.Enabled;
		}
	}
}
