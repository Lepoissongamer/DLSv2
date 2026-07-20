using System;
using System.Collections.Generic;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Threads
{
	// Token: 0x02000027 RID: 39
	internal class AiManager
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00007A78 File Offset: 0x00005C78
		public static void ScanProcess()
		{
			for (;;)
			{
				GameFiber.Sleep((int)Math.Max(1000U, CachedGameTime.GameTime - AiManager.lastScanTime));
				AiManager.lastScanTime = CachedGameTime.GameTime;
				if (!Game.IsPaused && !Game.Console.IsOpen)
				{
					int checksDone = 0;
					HashSet<Vehicle> hashSet = new HashSet<Vehicle>(World.GetAllVehicles());
					hashSet.ExceptWith(AiManager.scannedVehicles);
					foreach (Vehicle vehicle in hashSet)
					{
						if (vehicle.GetDLS() != null)
						{
							vehicle.GetManagedVehicle();
						}
						AiManager.scannedVehicles.Add(vehicle);
						checksDone++;
						if (checksDone % 10 == 0)
						{
							GameFiber.Yield();
						}
					}
				}
			}
		}

		// Token: 0x040000A5 RID: 165
		private static uint lastScanTime = CachedGameTime.GameTime;

		// Token: 0x040000A6 RID: 166
		private const int timeBetweenScans = 1000;

		// Token: 0x040000A7 RID: 167
		private const int yieldAfterScan = 10;

		// Token: 0x040000A8 RID: 168
		private const int timeBetweenMonitor = 100;

		// Token: 0x040000A9 RID: 169
		private static HashSet<Vehicle> scannedVehicles = new HashSet<Vehicle>();
	}
}
