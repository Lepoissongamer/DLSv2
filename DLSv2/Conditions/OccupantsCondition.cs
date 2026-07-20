using System;
using System.ComponentModel;
using System.Xml.Serialization;
using DLSv2.Core;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000067 RID: 103
	public class OccupantsCondition : VehicleMinMaxCondition
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000CE8D File Offset: 0x0000B08D
		protected override uint UpdateWait
		{
			get
			{
				return 100U;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000CE91 File Offset: 0x0000B091
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000CE99 File Offset: 0x0000B099
		[XmlAttribute("any")]
		public bool HasOccupants { get; set; } = true;

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000CECE File Offset: 0x0000B0CE
		[XmlIgnore]
		public bool? IsFull
		{
			get
			{
				if (!this.FullValueSpecified)
				{
					return null;
				}
				return new bool?(this.FullValue);
			}
			set
			{
				this.FullValueSpecified = value != null;
				this.FullValue = value != null && value.Value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000CEF6 File Offset: 0x0000B0F6
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000CEFE File Offset: 0x0000B0FE
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool FullValueSpecified { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000CF07 File Offset: 0x0000B107
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000CF0F File Offset: 0x0000B10F
		[XmlAttribute("full")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool FullValue { get; set; }

		// Token: 0x0600026B RID: 619 RVA: 0x0000CF18 File Offset: 0x0000B118
		protected virtual int GetNum(Vehicle v)
		{
			return v.Occupants.Length;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CF22 File Offset: 0x0000B122
		protected virtual int GetMaxSeats(Vehicle v)
		{
			return v.PassengerCapacity + 1;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000CF2C File Offset: 0x0000B12C
		protected virtual int GetSeatsLeft(Vehicle v)
		{
			return v.FreeSeatsCount;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000CF34 File Offset: 0x0000B134
		protected override bool Evaluate(ManagedVehicle veh)
		{
			if (this.HasOccupants && base.Min == null && base.Max == null)
			{
				base.Min = new float?((float)1);
			}
			int occs = this.GetNum(veh.Vehicle);
			bool ok = true;
			if (base.Min != null)
			{
				ok = ok && (float)occs >= base.Min.Value;
			}
			if (base.Max != null)
			{
				ok = ok && (float)occs <= base.Max.Value;
			}
			if (this.IsFull != null)
			{
				bool flag2;
				if (ok)
				{
					bool flag = this.GetSeatsLeft(veh.Vehicle) == 0;
					bool? isFull = this.IsFull;
					flag2 = (flag == isFull.GetValueOrDefault()) & (isFull != null);
				}
				else
				{
					flag2 = false;
				}
				ok = flag2;
			}
			return ok;
		}
	}
}
