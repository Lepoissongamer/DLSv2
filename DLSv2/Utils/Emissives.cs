using System;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000010 RID: 16
	public static class Emissives
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002DFC File Offset: 0x00000FFC
		public static bool GetLightEmissiveStatus(this Vehicle vehicle, Emissives.LightID lightId)
		{
			IntPtr drawHandler = Marshal.ReadIntPtr(vehicle.MemoryAddress + 72);
			if (drawHandler == IntPtr.Zero)
			{
				return false;
			}
			IntPtr customShaderEffect = Marshal.ReadIntPtr(drawHandler + 32);
			if (customShaderEffect == IntPtr.Zero)
			{
				return false;
			}
			float[] lightEmissives = Memory.GetArray<float>((ulong)(long)customShaderEffect, 32UL, 18);
			return lightEmissives != null && lightEmissives[(int)lightId] > 1f;
		}

		// Token: 0x0200008F RID: 143
		public enum LightID
		{
			// Token: 0x040001BA RID: 442
			defaultlight,
			// Token: 0x040001BB RID: 443
			headlight_l,
			// Token: 0x040001BC RID: 444
			headlight_r,
			// Token: 0x040001BD RID: 445
			taillight_l,
			// Token: 0x040001BE RID: 446
			taillight_r,
			// Token: 0x040001BF RID: 447
			indicator_lf,
			// Token: 0x040001C0 RID: 448
			indicator_rf,
			// Token: 0x040001C1 RID: 449
			indicator_lr,
			// Token: 0x040001C2 RID: 450
			indicator_rr,
			// Token: 0x040001C3 RID: 451
			brakelight_l,
			// Token: 0x040001C4 RID: 452
			brakelight_r,
			// Token: 0x040001C5 RID: 453
			brakelight_m,
			// Token: 0x040001C6 RID: 454
			reversinglight_l,
			// Token: 0x040001C7 RID: 455
			reversinglight_r,
			// Token: 0x040001C8 RID: 456
			extralight_1,
			// Token: 0x040001C9 RID: 457
			extralight_2,
			// Token: 0x040001CA RID: 458
			extralight_3,
			// Token: 0x040001CB RID: 459
			extralight_4
		}
	}
}
