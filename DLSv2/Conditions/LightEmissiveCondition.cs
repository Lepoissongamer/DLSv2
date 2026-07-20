using System;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x0200007B RID: 123
	public class LightEmissiveCondition : VehicleCondition
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000DBEC File Offset: 0x0000BDEC
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		[XmlAttribute("id")]
		public Emissives.LightID ID { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000DBFD File Offset: 0x0000BDFD
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000DC05 File Offset: 0x0000BE05
		[XmlAttribute("status")]
		public bool Status { get; set; }

		// Token: 0x060002F1 RID: 753 RVA: 0x0000DC0E File Offset: 0x0000BE0E
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.GetLightEmissiveStatus(this.ID) == this.Status;
		}
	}
}
