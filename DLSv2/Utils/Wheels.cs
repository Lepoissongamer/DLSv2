using System;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x0200001C RID: 28
	public static class Wheels
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00005C50 File Offset: 0x00003E50
		public static void MemoryInit()
		{
			IntPtr address = Game.FindPattern("3B B7 ?? ?? ?? ?? 7D 0D");
			if (Memory.AssertAddress(address, "CVehicle_WheelsOffset"))
			{
				Wheels.CVehicle_WheelsOffset = Marshal.ReadInt32(address + 2) - 8;
				string.Format("  CVehicle_WheelsOffset = {0}", Wheels.CVehicle_WheelsOffset).ToLog(LogLevel.DEBUG);
				Wheels.CWheels_WheelCountOffset = Marshal.ReadInt32(address + 2);
				string.Format("  CWheels_WheelCountOffset = {0}", Wheels.CWheels_WheelCountOffset).ToLog(LogLevel.DEBUG);
			}
			address = Game.FindPattern("74 ?? F3 0F 58 89 ?? ?? 00 00 F3 0F");
			if (Memory.AssertAddress(address, "CWheel_BrakePressureOffset"))
			{
				Wheels.CWheel_BrakePressureOffset = Marshal.ReadInt32(address + 6);
				string.Format("  CWheel_BrakePressureOffset = {0}", Wheels.CWheel_BrakePressureOffset).ToLog(LogLevel.DEBUG);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005D10 File Offset: 0x00003F10
		public static float GetBrakePressure(this Vehicle vehicle, int wheelIndex)
		{
			IntPtr address = vehicle.MemoryAddress;
			if (Wheels.CVehicle_WheelsOffset == 0)
			{
				return -1f;
			}
			IntPtr wheelsPtr = Marshal.ReadIntPtr(address + Wheels.CVehicle_WheelsOffset);
			if (vehicle.GetNumWheels() == -1)
			{
				return -1f;
			}
			IntPtr wheelPtr = Marshal.ReadIntPtr(wheelsPtr + 8 * wheelIndex);
			if (Wheels.CWheel_BrakePressureOffset == 0)
			{
				return -1f;
			}
			return (float)Marshal.ReadInt32(wheelPtr + Wheels.CWheel_BrakePressureOffset);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005D80 File Offset: 0x00003F80
		public static int GetNumWheels(this Vehicle vehicle)
		{
			IntPtr address = vehicle.MemoryAddress;
			if (Wheels.CWheels_WheelCountOffset == 0)
			{
				return -1;
			}
			return Marshal.ReadInt32(address + Wheels.CWheels_WheelCountOffset);
		}

		// Token: 0x04000090 RID: 144
		public static int CVehicle_WheelsOffset;

		// Token: 0x04000091 RID: 145
		public static int CWheels_WheelCountOffset;

		// Token: 0x04000092 RID: 146
		public static int CWheel_BrakePressureOffset;
	}
}
