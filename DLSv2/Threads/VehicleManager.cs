using System;
using System.Collections.Generic;
using System.Linq;
using DLSv2.Core;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Threads
{
	// Token: 0x02000026 RID: 38
	internal static class VehicleManager
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x000078CC File Offset: 0x00005ACC
		internal static void Process()
		{
			for (;;)
			{
				GameFiber.Yield();
				if (!Game.IsPaused && !Game.Console.IsOpen)
				{
					foreach (ManagedVehicle mv in Entrypoint.ManagedVehicles.Values.ToArray<ManagedVehicle>())
					{
						if (mv.Vehicle)
						{
							foreach (BaseCondition baseCondition in mv.Conditions)
							{
								baseCondition.Update(mv);
							}
							if (mv.LightsOn != mv.Vehicle.IsSirenOn)
							{
								mv.LightsOn = mv.Vehicle.IsSirenOn;
								mv.UpdateLights();
							}
							else if (mv.lightsNeedUpdate)
							{
								mv.UpdateLights();
							}
							else if (mv.LightsOn)
							{
								mv.ProcessExtendedSequences(false);
							}
						}
						else
						{
							Entrypoint.ManagedVehicles.Remove(mv.Vehicle);
							if (Entrypoint.ELUsedPool.ContainsKey(mv.VehicleHandle))
							{
								("Moving " + mv.VehicleHandle.ToString() + " to Available Pool").ToLog(LogLevel.INFO);
								Entrypoint.ELAvailablePool.Add(Entrypoint.ELUsedPool[mv.VehicleHandle]);
								Entrypoint.ELUsedPool.Remove(mv.VehicleHandle);
							}
							foreach (KeyValuePair<string, int> soundId in mv.SoundIds.ToArray<KeyValuePair<string, int>>())
							{
								mv.StopMode(soundId.Key);
							}
						}
					}
				}
			}
		}
	}
}
