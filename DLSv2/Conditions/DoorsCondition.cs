using System;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000074 RID: 116
	public class DoorsCondition : VehicleCondition
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000D6AF File Offset: 0x0000B8AF
		protected override uint UpdateWait
		{
			get
			{
				return 50U;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000D6B3 File Offset: 0x0000B8B3
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000D6BB File Offset: 0x0000B8BB
		[XmlAttribute("door")]
		public DoorsCondition.DoorList DoorIndex { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		[XmlAttribute("state")]
		public DoorsCondition.DoorState State { get; set; }

		// Token: 0x060002BC RID: 700 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		protected override bool Evaluate(ManagedVehicle veh)
		{
			VehicleDoor door = veh.Vehicle.Doors[(int)this.DoorIndex];
			switch (this.State)
			{
			case DoorsCondition.DoorState.FullyOpen:
				return door.IsFullyOpen;
			case DoorsCondition.DoorState.Closed:
				return !door.IsOpen;
			case DoorsCondition.DoorState.Damaged:
				return door.IsDamaged;
			}
			return door.IsOpen;
		}

		// Token: 0x020000D8 RID: 216
		public enum DoorState
		{
			// Token: 0x04000267 RID: 615
			Open,
			// Token: 0x04000268 RID: 616
			FullyOpen,
			// Token: 0x04000269 RID: 617
			Closed,
			// Token: 0x0400026A RID: 618
			Damaged
		}

		// Token: 0x020000D9 RID: 217
		public enum DoorList
		{
			// Token: 0x0400026C RID: 620
			FrontLeft,
			// Token: 0x0400026D RID: 621
			FrontRight,
			// Token: 0x0400026E RID: 622
			RearLeft,
			// Token: 0x0400026F RID: 623
			RearRight,
			// Token: 0x04000270 RID: 624
			Hood,
			// Token: 0x04000271 RID: 625
			Trunk,
			// Token: 0x04000272 RID: 626
			Bonnet = 4,
			// Token: 0x04000273 RID: 627
			Boot
		}
	}
}
