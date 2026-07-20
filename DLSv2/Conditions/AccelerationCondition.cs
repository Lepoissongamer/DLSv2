using System;
using System.ComponentModel;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;

namespace DLSv2.Conditions
{
	// Token: 0x02000076 RID: 118
	public class AccelerationCondition : VehicleCondition<AccelerationCondition.AccelInstance>
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		protected override bool Evaluate(ManagedVehicle veh)
		{
			AccelerationCondition.AccelInstance instance = this.GetInstance(veh) as AccelerationCondition.AccelInstance;
			float speed = Math.Abs(veh.Vehicle.GetForwardSpeed());
			float time = CachedGameTime.GameTime;
			float accel = (speed - instance.LastSpeed) / (time - instance.LastTime) * 1000f;
			instance.LastSpeed = speed;
			instance.LastTime = CachedGameTime.GameTime;
			bool ok = true;
			if (this.Min != null)
			{
				ok = ok && accel > this.Min.Value;
			}
			if (this.Max != null)
			{
				ok = ok && accel < this.Max.Value;
			}
			return ok;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000D984 File Offset: 0x0000BB84
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000D9AE File Offset: 0x0000BBAE
		[XmlIgnore]
		public float? Min
		{
			get
			{
				if (!this.MinValueSpecified)
				{
					return null;
				}
				return new float?(this.MinValue);
			}
			set
			{
				this.MinValueSpecified = value != null;
				if (value != null)
				{
					this.MinValue = value.Value;
					return;
				}
				this.MinValue = 0f;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000D9DF File Offset: 0x0000BBDF
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000D9E7 File Offset: 0x0000BBE7
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MinValueSpecified { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		[XmlAttribute("min")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MinValue { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000DA04 File Offset: 0x0000BC04
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000DA2E File Offset: 0x0000BC2E
		[XmlIgnore]
		public float? Max
		{
			get
			{
				if (!this.MaxValueSpecified)
				{
					return null;
				}
				return new float?(this.MaxValue);
			}
			set
			{
				this.MaxValueSpecified = value != null;
				if (value != null)
				{
					this.MaxValue = value.Value;
					return;
				}
				this.MaxValue = 0f;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000DA5F File Offset: 0x0000BC5F
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000DA67 File Offset: 0x0000BC67
		[XmlIgnore]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MaxValueSpecified { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000DA70 File Offset: 0x0000BC70
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000DA78 File Offset: 0x0000BC78
		[XmlAttribute("max")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float MaxValue { get; set; }

		// Token: 0x020000DB RID: 219
		public class AccelInstance : BaseCondition.ConditionInstance
		{
			// Token: 0x06000394 RID: 916 RVA: 0x0000EF57 File Offset: 0x0000D157
			public AccelInstance(AccelerationCondition condition)
				: base(condition)
			{
			}

			// Token: 0x06000395 RID: 917 RVA: 0x0000EF60 File Offset: 0x0000D160
			public AccelInstance()
			{
			}

			// Token: 0x04000279 RID: 633
			public float LastSpeed;

			// Token: 0x0400027A RID: 634
			public uint LastTime;
		}
	}
}
