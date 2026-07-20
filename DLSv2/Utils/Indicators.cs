using System;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000012 RID: 18
	public static class Indicators
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00002F68 File Offset: 0x00001168
		public static void MemoryInit()
		{
			IntPtr address = Game.FindPattern("FD 02 DB 08 98 ?? ?? ?? ?? 48 8B 5C 24 30");
			if (Memory.AssertAddress(address, "CVehicle_IndicatorsOffset"))
			{
				Indicators.CVehicle_IndicatorsOffset = Marshal.ReadInt32(address - 4);
				string.Format("  CVehicle_IndicatorsOffset = {0}", Indicators.CVehicle_IndicatorsOffset).ToLog(LogLevel.DEBUG);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002FB8 File Offset: 0x000011B8
		public static VehicleIndicatorLightsStatus GetIndicatorStatus(this Vehicle vehicle)
		{
			IntPtr address = vehicle.MemoryAddress;
			if (Indicators.CVehicle_IndicatorsOffset == 0)
			{
				return VehicleIndicatorLightsStatus.Off;
			}
			int status = Marshal.ReadInt32(address + Indicators.CVehicle_IndicatorsOffset) & 3;
			return (VehicleIndicatorLightsStatus)(((status & 1) << 1) | ((status & 2) >> 1));
		}

		// Token: 0x0400000B RID: 11
		public static int CVehicle_IndicatorsOffset;
	}
}
