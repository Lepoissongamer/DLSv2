using System;
using System.Xml.Serialization;
using DLSv2.Utils;

namespace DLSv2.Core
{
	// Token: 0x0200002B RID: 43
	public abstract class BaseCondition
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00008EC5 File Offset: 0x000070C5
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00008ECD File Offset: 0x000070CD
		[XmlAttribute("delay_time")]
		public int DelayTime { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00008ED6 File Offset: 0x000070D6
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00008EDE File Offset: 0x000070DE
		[XmlAttribute("max_on_time")]
		public int MaxOnTime { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00008EE7 File Offset: 0x000070E7
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00008EEF File Offset: 0x000070EF
		[XmlAttribute("min_on_time")]
		public int MinOnTime { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00008EF8 File Offset: 0x000070F8
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00008F00 File Offset: 0x00007100
		[XmlAttribute("stay_on_time")]
		public int StayOnTime { get; set; }

		// Token: 0x06000102 RID: 258
		public abstract BaseCondition.ConditionInstance GetInstance(ManagedVehicle veh);

		// Token: 0x06000103 RID: 259 RVA: 0x00008F09 File Offset: 0x00007109
		public bool Update(ManagedVehicle veh)
		{
			return this.GetInstance(veh).Update(veh);
		}

		// Token: 0x06000104 RID: 260
		protected abstract bool Evaluate(ManagedVehicle veh);

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00008F18 File Offset: 0x00007118
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00008F20 File Offset: 0x00007120
		[XmlIgnore]
		protected virtual uint UpdateWait { get; set; }

		// Token: 0x020000C0 RID: 192
		public class ConditionInstance
		{
			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000346 RID: 838 RVA: 0x0000E35E File Offset: 0x0000C55E
			// (set) Token: 0x06000347 RID: 839 RVA: 0x0000E366 File Offset: 0x0000C566
			public BaseCondition Condition { get; set; }

			// Token: 0x06000348 RID: 840 RVA: 0x0000E36F File Offset: 0x0000C56F
			public ConditionInstance()
			{
			}

			// Token: 0x06000349 RID: 841 RVA: 0x0000E377 File Offset: 0x0000C577
			public ConditionInstance(BaseCondition condition)
			{
				this.Condition = condition;
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x0600034A RID: 842 RVA: 0x0000E386 File Offset: 0x0000C586
			public bool LastTriggered
			{
				get
				{
					return this.lastExternalState;
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x0600034B RID: 843 RVA: 0x0000E38E File Offset: 0x0000C58E
			public bool LastCalculated
			{
				get
				{
					return this.lastCalcResult;
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x0600034C RID: 844 RVA: 0x0000E396 File Offset: 0x0000C596
			public uint TimeSinceUpdate
			{
				get
				{
					return CachedGameTime.GameTime - this.lastCalcTime;
				}
			}

			// Token: 0x14000006 RID: 6
			// (add) Token: 0x0600034D RID: 845 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
			// (remove) Token: 0x0600034E RID: 846 RVA: 0x0000E3DC File Offset: 0x0000C5DC
			public event BaseCondition.ConditionInstance.TriggerEvent OnInstanceTriggered;

			// Token: 0x14000007 RID: 7
			// (add) Token: 0x0600034F RID: 847 RVA: 0x0000E414 File Offset: 0x0000C614
			// (remove) Token: 0x06000350 RID: 848 RVA: 0x0000E448 File Offset: 0x0000C648
			public static event BaseCondition.ConditionInstance.TriggerEvent OnAnyTriggered;

			// Token: 0x06000351 RID: 849 RVA: 0x0000E47C File Offset: 0x0000C67C
			public bool Update(ManagedVehicle veh)
			{
				if (CachedGameTime.GameTime <= this.lastCalcTime + this.Condition.UpdateWait)
				{
					return this.lastExternalState;
				}
				this.lastCalcTime = CachedGameTime.GameTime;
				bool newCalcState = this.Condition.Evaluate(veh);
				if (newCalcState != this.lastCalcResult)
				{
					this.lastCalcResult = newCalcState;
					this.lastCalcChangedTime = CachedGameTime.GameTime;
				}
				uint timeSinceCalcChanged = CachedGameTime.GameTime - this.lastCalcChangedTime;
				uint timeSinceExternalOn = CachedGameTime.GameTime - this.lastExternalChangedOnTime;
				bool newExternalState = newCalcState;
				if (newCalcState && !this.lastExternalState && this.Condition.DelayTime > 0 && (ulong)timeSinceCalcChanged < (ulong)((long)this.Condition.DelayTime))
				{
					newExternalState = false;
				}
				if (newCalcState && this.Condition.MaxOnTime > 0 && ((ulong)timeSinceCalcChanged > (ulong)((long)this.Condition.MaxOnTime) || (this.lastExternalState && (ulong)timeSinceExternalOn > (ulong)((long)this.Condition.MaxOnTime))))
				{
					newExternalState = false;
				}
				if (!newCalcState && this.lastExternalState && this.Condition.MinOnTime > 0 && (ulong)timeSinceExternalOn < (ulong)((long)this.Condition.MinOnTime))
				{
					newExternalState = true;
				}
				if (!newCalcState && this.lastExternalState && this.Condition.StayOnTime > 0 && (ulong)timeSinceCalcChanged < (ulong)((long)this.Condition.StayOnTime))
				{
					newExternalState = true;
				}
				if (newExternalState == this.lastExternalState)
				{
					return this.lastExternalState;
				}
				this.lastExternalState = newExternalState;
				if (newExternalState)
				{
					this.lastExternalChangedOnTime = CachedGameTime.GameTime;
				}
				BaseCondition.ConditionInstance.TriggerEvent onInstanceTriggered = this.OnInstanceTriggered;
				if (onInstanceTriggered != null)
				{
					onInstanceTriggered(this, this.Condition, newExternalState);
				}
				BaseCondition.ConditionInstance.TriggerEvent onAnyTriggered = BaseCondition.ConditionInstance.OnAnyTriggered;
				if (onAnyTriggered != null)
				{
					onAnyTriggered(this, this.Condition, newExternalState);
				}
				return newExternalState;
			}

			// Token: 0x0400022D RID: 557
			private uint lastCalcTime;

			// Token: 0x0400022E RID: 558
			private bool lastCalcResult;

			// Token: 0x0400022F RID: 559
			private uint lastCalcChangedTime;

			// Token: 0x04000230 RID: 560
			private bool lastExternalState;

			// Token: 0x04000231 RID: 561
			private uint lastExternalChangedOnTime;

			// Token: 0x020000E1 RID: 225
			// (Invoke) Token: 0x06000397 RID: 919
			public delegate void TriggerEvent(BaseCondition.ConditionInstance sender, BaseCondition condition, bool state);
		}
	}
}
