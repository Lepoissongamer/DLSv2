using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000066 RID: 102
	public class SeatsCondition : VehicleCondition
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CD00 File Offset: 0x0000AF00
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000CD04 File Offset: 0x0000AF04
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000CD0C File Offset: 0x0000AF0C
		[XmlAttribute("occupied")]
		public bool SeatsOccupied { get; set; } = true;

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000CD15 File Offset: 0x0000AF15
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000CD1D File Offset: 0x0000AF1D
		[XmlAttribute("all")]
		public bool AllSeats { get; set; } = true;

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000CD26 File Offset: 0x0000AF26
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000CD2E File Offset: 0x0000AF2E
		[XmlText]
		public string Seats { get; set; } = "";

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000CD38 File Offset: 0x0000AF38
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000CDA5 File Offset: 0x0000AFA5
		[XmlIgnore]
		public int[] SeatIndices
		{
			get
			{
				if (this.seatIndices == null)
				{
					this.seatIndices = new List<int>();
					string[] array = this.Seats.Split(new char[] { ',' });
					for (int i = 0; i < array.Length; i++)
					{
						int index;
						if (int.TryParse(array[i].Trim(), out index))
						{
							this.seatIndices.Add(index);
						}
					}
				}
				return this.seatIndices.ToArray();
			}
			set
			{
				this.seatIndices = value.ToList<int>();
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
		public SeatsCondition()
		{
			List<int> indices = new List<int>();
			string[] array = this.Seats.Split(new char[] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				int index;
				if (int.TryParse(array[i].Trim(), out index))
				{
					indices.Add(index);
				}
			}
			this.seatIndices = indices;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000CE2C File Offset: 0x0000B02C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			Vehicle v = veh.Vehicle;
			bool any = false;
			bool all = true;
			foreach (int seat in this.SeatIndices)
			{
				bool seatOK = v.IsSeatFree(seat) != this.SeatsOccupied;
				any = any || seatOK;
				all = all && seatOK;
			}
			if (!this.AllSeats)
			{
				return any;
			}
			return all;
		}

		// Token: 0x0400016D RID: 365
		[XmlIgnore]
		private List<int> seatIndices;
	}
}
