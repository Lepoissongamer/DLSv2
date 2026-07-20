using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x0200001A RID: 26
	public static class VehicleNatives
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00005548 File Offset: 0x00003748
		public static float GetForwardSpeed(this Vehicle vehicle)
		{
			if (VehicleNatives.__o__0.__p__2 == null)
			{
				VehicleNatives.__o__0.__p__2 = CallSite<Func<CallSite, object, float>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(float), typeof(VehicleNatives)));
			}
			Func<CallSite, object, float> target = VehicleNatives.__o__0.__p__2.Target;
			CallSite __p__ = VehicleNatives.__o__0.__p__2;
			if (VehicleNatives.__o__0.__p__1 == null)
			{
				VehicleNatives.__o__0.__p__1 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Y", typeof(VehicleNatives), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			Func<CallSite, object, object> target2 = VehicleNatives.__o__0.__p__1.Target;
			CallSite __p__2 = VehicleNatives.__o__0.__p__1;
			if (VehicleNatives.__o__0.__p__0 == null)
			{
				VehicleNatives.__o__0.__p__0 = CallSite<Func<CallSite, object, Vehicle, bool, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_ENTITY_SPEED_VECTOR", new Type[] { typeof(Vector3) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			return target(__p__, target2(__p__2, VehicleNatives.__o__0.__p__0.Target(VehicleNatives.__o__0.__p__0, NativeFunction.Natives, vehicle, true)));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005658 File Offset: 0x00003858
		public static int GetLivery(this Vehicle vehicle)
		{
			if (VehicleNatives.__o__1.__p__1 == null)
			{
				VehicleNatives.__o__1.__p__1 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(VehicleNatives)));
			}
			Func<CallSite, object, int> target = VehicleNatives.__o__1.__p__1.Target;
			CallSite __p__ = VehicleNatives.__o__1.__p__1;
			if (VehicleNatives.__o__1.__p__0 == null)
			{
				VehicleNatives.__o__1.__p__0 = CallSite<Func<CallSite, object, Vehicle, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_VEHICLE_LIVERY", new Type[] { typeof(int) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, VehicleNatives.__o__1.__p__0.Target(VehicleNatives.__o__1.__p__0, NativeFunction.Natives, vehicle));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005714 File Offset: 0x00003914
		public static float GetPetrolTankHealth(this Vehicle vehicle)
		{
			if (VehicleNatives.__o__2.__p__1 == null)
			{
				VehicleNatives.__o__2.__p__1 = CallSite<Func<CallSite, object, float>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(float), typeof(VehicleNatives)));
			}
			Func<CallSite, object, float> target = VehicleNatives.__o__2.__p__1.Target;
			CallSite __p__ = VehicleNatives.__o__2.__p__1;
			if (VehicleNatives.__o__2.__p__0 == null)
			{
				VehicleNatives.__o__2.__p__0 = CallSite<Func<CallSite, object, Vehicle, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_VEHICLE_PETROL_TANK_HEALTH", new Type[] { typeof(float) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, VehicleNatives.__o__2.__p__0.Target(VehicleNatives.__o__2.__p__0, NativeFunction.Natives, vehicle));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000057CD File Offset: 0x000039CD
		public static bool IsHeadlightDamaged(this Vehicle vehicle, bool left)
		{
			return NativeFunction.CallByName<bool>(left ? "GET_IS_LEFT_VEHICLE_HEADLIGHT_DAMAGED" : "GET_IS_RIGHT_VEHICLE_HEADLIGHT_DAMAGED", new NativeArgument[] { vehicle });
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000057F4 File Offset: 0x000039F4
		public static bool AreBothHeadlightsDamaged(this Vehicle vehicle)
		{
			if (VehicleNatives.__o__4.__p__1 == null)
			{
				VehicleNatives.__o__4.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(VehicleNatives)));
			}
			Func<CallSite, object, bool> target = VehicleNatives.__o__4.__p__1.Target;
			CallSite __p__ = VehicleNatives.__o__4.__p__1;
			if (VehicleNatives.__o__4.__p__0 == null)
			{
				VehicleNatives.__o__4.__p__0 = CallSite<Func<CallSite, object, Vehicle, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_BOTH_VEHICLE_HEADLIGHTS_DAMAGED", new Type[] { typeof(bool) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, VehicleNatives.__o__4.__p__0.Target(VehicleNatives.__o__4.__p__0, NativeFunction.Natives, vehicle));
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000058AD File Offset: 0x00003AAD
		public static bool IsBumperBroken(this Vehicle vehicle, bool front, bool detached)
		{
			return NativeFunction.CallByName<bool>(detached ? "IS_VEHICLE_BUMPER_BROKEN_OFF" : "IS_VEHICLE_BUMPER_BOUNCING", new NativeArgument[] { vehicle, front });
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000058DC File Offset: 0x00003ADC
		public static bool HasExtra(this Vehicle vehicle, int extra)
		{
			if (VehicleNatives.__o__6.__p__1 == null)
			{
				VehicleNatives.__o__6.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(VehicleNatives)));
			}
			Func<CallSite, object, bool> target = VehicleNatives.__o__6.__p__1.Target;
			CallSite __p__ = VehicleNatives.__o__6.__p__1;
			if (VehicleNatives.__o__6.__p__0 == null)
			{
				VehicleNatives.__o__6.__p__0 = CallSite<Func<CallSite, object, Vehicle, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "DoesExtraExist", new Type[] { typeof(bool) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, VehicleNatives.__o__6.__p__0.Target(VehicleNatives.__o__6.__p__0, NativeFunction.Natives, vehicle, extra));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000059A0 File Offset: 0x00003BA0
		public static bool IsExtraEnabled(this Vehicle vehicle, int extra)
		{
			if (VehicleNatives.__o__7.__p__1 == null)
			{
				VehicleNatives.__o__7.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(VehicleNatives)));
			}
			Func<CallSite, object, bool> target = VehicleNatives.__o__7.__p__1.Target;
			CallSite __p__ = VehicleNatives.__o__7.__p__1;
			if (VehicleNatives.__o__7.__p__0 == null)
			{
				VehicleNatives.__o__7.__p__0 = CallSite<Func<CallSite, object, Vehicle, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "IsVehicleExtraTurnedOn", new Type[] { typeof(bool) }, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, VehicleNatives.__o__7.__p__0.Target(VehicleNatives.__o__7.__p__0, NativeFunction.Natives, vehicle, extra));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005A64 File Offset: 0x00003C64
		public static void SetExtra(this Vehicle vehicle, int extra, bool enabled)
		{
			if (VehicleNatives.__o__8.__p__0 == null)
			{
				VehicleNatives.__o__8.__p__0 = CallSite<Action<CallSite, object, Vehicle, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SetVehicleExtra", null, typeof(VehicleNatives), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			VehicleNatives.__o__8.__p__0.Target(VehicleNatives.__o__8.__p__0, NativeFunction.Natives, vehicle, extra, !enabled);
		}
		private static class __o__0
		{
			public static CallSite<Func<CallSite, object, Vehicle, bool, object>> __p__0;
			public static CallSite<Func<CallSite, object, object>> __p__1;
			public static CallSite<Func<CallSite, object, float>> __p__2;
		}

		private static class __o__1
		{
			public static CallSite<Func<CallSite, object, Vehicle, object>> __p__0;
			public static CallSite<Func<CallSite, object, int>> __p__1;
		}

		private static class __o__2
		{
			public static CallSite<Func<CallSite, object, Vehicle, object>> __p__0;
			public static CallSite<Func<CallSite, object, float>> __p__1;
		}

		private static class __o__4
		{
			public static CallSite<Func<CallSite, object, Vehicle, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__6
		{
			public static CallSite<Func<CallSite, object, Vehicle, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__7
		{
			public static CallSite<Func<CallSite, object, Vehicle, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__8
		{
			public static CallSite<Action<CallSite, object, Vehicle, int, bool>> __p__0;
		}

	}
}
