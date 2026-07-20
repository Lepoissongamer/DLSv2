using System;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000068 RID: 104
	public class PassengersCondition : OccupantsCondition
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0000D02B File Offset: 0x0000B22B
		protected override int GetNum(Vehicle v)
		{
			return v.PassengerCount;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000D033 File Offset: 0x0000B233
		protected override int GetMaxSeats(Vehicle v)
		{
			return v.PassengerCapacity;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000D03B File Offset: 0x0000B23B
		protected override int GetSeatsLeft(Vehicle v)
		{
			return v.FreePassengerSeatsCount;
		}
	}
}
