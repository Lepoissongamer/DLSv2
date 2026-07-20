using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000065 RID: 101
	public class DriverCondition : VehicleCondition
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000CCC7 File Offset: 0x0000AEC7
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000CCCB File Offset: 0x0000AECB
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000CCD3 File Offset: 0x0000AED3
		[XmlAttribute("has_driver")]
		public bool HasDriver { get; set; } = true;

		// Token: 0x06000255 RID: 597 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return veh.Vehicle.HasDriver == this.HasDriver;
		}
	}
}
