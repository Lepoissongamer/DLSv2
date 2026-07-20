using System;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000011 RID: 17
	internal static class ExtraRepairPatch
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002E68 File Offset: 0x00001068
		public static void MemoryInit()
		{
			IntPtr address = Game.FindPattern("48 8B CB ?? ?? ?? ?? 00 00 48 8B ?? ?? 8B 81 ?? ?? 00 00");
			if (Memory.AssertAddress(address, "ExtraRepairPatch"))
			{
				ExtraRepairPatch.location = address + 3;
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002E9C File Offset: 0x0000109C
		public static bool Patch()
		{
			if (ExtraRepairPatch.Patched)
			{
				return true;
			}
			bool flag;
			try
			{
				if (ExtraRepairPatch.location == IntPtr.Zero)
				{
					flag = false;
				}
				else
				{
					if (ExtraRepairPatch.extraRepairBytes == 0)
					{
						ExtraRepairPatch.extraRepairBytes = Marshal.ReadInt32(ExtraRepairPatch.location);
					}
					Marshal.WriteInt32(ExtraRepairPatch.location, 0);
					ExtraRepairPatch.Patched = true;
					flag = true;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002F0C File Offset: 0x0000110C
		public static bool Remove()
		{
			if (!ExtraRepairPatch.Patched || ExtraRepairPatch.extraRepairBytes == 0)
			{
				return false;
			}
			bool flag;
			try
			{
				Marshal.WriteInt32(ExtraRepairPatch.location, ExtraRepairPatch.extraRepairBytes);
				ExtraRepairPatch.Patched = false;
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x04000008 RID: 8
		private static IntPtr location = IntPtr.Zero;

		// Token: 0x04000009 RID: 9
		private static bool Patched;

		// Token: 0x0400000A RID: 10
		private static int extraRepairBytes;
	}
}
