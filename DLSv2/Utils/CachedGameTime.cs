using System;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x0200000F RID: 15
	internal static class CachedGameTime
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002DD7 File Offset: 0x00000FD7
		public static uint GameTime
		{
			get
			{
				return CachedGameTime.lastGameTime;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002DDE File Offset: 0x00000FDE
		internal static void Process()
		{
			for (;;)
			{
				CachedGameTime.lastGameTime = Game.GameTime;
				GameFiber.Yield();
			}
		}

		// Token: 0x04000007 RID: 7
		private static uint lastGameTime = Game.GameTime;
	}
}
