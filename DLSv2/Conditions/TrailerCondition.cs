using System;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000079 RID: 121
	public class TrailerCondition : VehicleCondition
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000DAF5 File Offset: 0x0000BCF5
		protected override uint UpdateWait
		{
			get
			{
				return 10U;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000DAF9 File Offset: 0x0000BCF9
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000DB01 File Offset: 0x0000BD01
		[XmlAttribute("attached")]
		public bool HasTrailer { get; set; } = true;

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000DB0A File Offset: 0x0000BD0A
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000DB12 File Offset: 0x0000BD12
		[XmlAttribute("model")]
		public string TrailerModel { get; set; }

		// Token: 0x060002E5 RID: 741 RVA: 0x0000DB1C File Offset: 0x0000BD1C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			if (this.TrailerModel == null)
			{
				return veh.Vehicle.HasTrailer == this.HasTrailer;
			}
			if (!veh.Vehicle.HasTrailer)
			{
				return !this.HasTrailer;
			}
			return veh.Vehicle.Trailer.Model == new Model(this.TrailerModel);
		}
	}
}
