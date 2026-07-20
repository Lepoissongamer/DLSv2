using System;
using System.Collections.Generic;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x0200001E RID: 30
	internal static class SyncManager
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00005E8C File Offset: 0x0000408C
		internal static void AddDriftRange(Model model, float range)
		{
			if (!SyncManager.DriftRanges.ContainsKey(model) && range != 0f)
			{
				SyncManager.DriftRanges.Add(model, range);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005EB0 File Offset: 0x000040B0
		internal static float? GetAdjustedMultiplier(Vehicle vehicle, float initial)
		{
			if (!SyncManager.DriftRanges.ContainsKey(vehicle.Model))
			{
				return null;
			}
			float drift;
			if (!SyncManager.DriftMultipliers.TryGetValue(vehicle, out drift))
			{
				float range = Math.Abs(SyncManager.DriftRanges[vehicle.Model]);
				drift = MathHelper.GetRandomSingle(-range, range);
				SyncManager.DriftMultipliers.Add(vehicle, drift);
			}
			return new float?(initial * (1f + drift));
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005F24 File Offset: 0x00004124
		internal static void AddSyncGroup(Model model, string group)
		{
			if (string.IsNullOrWhiteSpace(group))
			{
				return;
			}
			group = group.Trim().ToUpper();
			if (!SyncManager.SyncGroups.ContainsKey(group))
			{
				SyncManager.SyncGroups.Add(model, Game.GetHashKey(group) % 60000U);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005F70 File Offset: 0x00004170
		internal static void SyncSirens(Vehicle vehicle)
		{
			uint offset;
			if (SyncManager.SyncGroups.TryGetValue(vehicle.Model, out offset))
			{
				new SirenInstance(vehicle).SetSirenOnTime(offset, 10U, true);
			}
		}

		// Token: 0x04000093 RID: 147
		internal static Dictionary<Model, uint> SyncGroups = new Dictionary<Model, uint>();

		// Token: 0x04000094 RID: 148
		internal static Dictionary<Model, float> DriftRanges = new Dictionary<Model, float>();

		// Token: 0x04000095 RID: 149
		internal static Dictionary<Vehicle, float> DriftMultipliers = new Dictionary<Vehicle, float>();
	}
}
