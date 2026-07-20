using System;
using System.Collections.Generic;
using System.Linq;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x0200001B RID: 27
	internal static class VehicleOwner
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000094 RID: 148 RVA: 0x00005AEC File Offset: 0x00003CEC
		// (remove) Token: 0x06000095 RID: 149 RVA: 0x00005B20 File Offset: 0x00003D20
		public static event VehicleOwner.IsPlayerVehicleChangedEvent OnIsPlayerVehicleChanged;

		// Token: 0x06000096 RID: 150 RVA: 0x00005B54 File Offset: 0x00003D54
		static VehicleOwner()
		{
			Vehicle lv = Game.LocalPlayer.Character.LastVehicle;
			if (lv && (!lv.HasDriver || lv.Driver.IsPlayer))
			{
				VehicleOwner.cachedPlayerVehicles.Add(lv);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005BA4 File Offset: 0x00003DA4
		public static bool IsPlayerVehicle(this Vehicle veh)
		{
			return VehicleOwner.cachedPlayerVehicles.Contains(veh);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005BB4 File Offset: 0x00003DB4
		public static void Process()
		{
			foreach (Vehicle v in VehicleOwner.cachedPlayerVehicles.ToArray<Vehicle>())
			{
				if (!v || (v.HasDriver && !v.Driver.IsPlayer))
				{
					VehicleOwner.cachedPlayerVehicles.Remove(v);
					if (v)
					{
						VehicleOwner.IsPlayerVehicleChangedEvent onIsPlayerVehicleChanged = VehicleOwner.OnIsPlayerVehicleChanged;
						if (onIsPlayerVehicleChanged != null)
						{
							onIsPlayerVehicleChanged(v, false);
						}
					}
				}
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005C21 File Offset: 0x00003E21
		public static void AddPlayerVehicle(Vehicle veh)
		{
			if (!VehicleOwner.cachedPlayerVehicles.Contains(veh))
			{
				VehicleOwner.cachedPlayerVehicles.Add(veh);
				VehicleOwner.IsPlayerVehicleChangedEvent onIsPlayerVehicleChanged = VehicleOwner.OnIsPlayerVehicleChanged;
				if (onIsPlayerVehicleChanged == null)
				{
					return;
				}
				onIsPlayerVehicleChanged(veh, true);
			}
		}

		// Token: 0x0400008F RID: 143
		private static HashSet<Vehicle> cachedPlayerVehicles = new HashSet<Vehicle>();

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x06000325 RID: 805
		public delegate void IsPlayerVehicleChangedEvent(Vehicle vehicle, bool isPlayerVehicle);
	}
}
