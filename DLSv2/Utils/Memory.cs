using System;
using System.Runtime.InteropServices;

namespace DLSv2.Utils
{
	// Token: 0x0200001D RID: 29
	internal class Memory
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00005DAD File Offset: 0x00003FAD
		public Memory()
		{
			SirenInstance.MemoryInit();
			SirenSounds.MemoryInit();
			Wheels.MemoryInit();
			ExtraRepairPatch.MemoryInit();
			Indicators.MemoryInit();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005DD0 File Offset: 0x00003FD0
		public static bool AssertAddress(IntPtr address, string name)
		{
			if (address != IntPtr.Zero)
			{
				string.Format("  {0} @ {1:X}", name, (ulong)(long)address).ToLog(LogLevel.DEBUG);
				return true;
			}
			("Incompatible game version, couldn't find " + name + " instance.").ToLog(LogLevel.ERROR);
			return false;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005E20 File Offset: 0x00004020
		public static T[] GetArray<T>(ulong pointer, ulong offset = 0UL, int length = 1)
		{
			T[] array2;
			try
			{
				T[] array = new T[length];
				for (int i = 0; i < length; i++)
				{
					IntPtr address = (IntPtr)(long)(pointer + offset + (ulong)(i * Marshal.SizeOf(typeof(T))));
					array[i] = (T)Marshal.PtrToStructure(address, typeof(T));
				}
				array2 = array;
			}
			catch (Exception e)
			{
				("MEMORY GET ERROR: " + e.Message).ToLog(LogLevel.ERROR);
				array2 = null;
			}
			return array2;
		}
	}
}
