using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x02000013 RID: 19
	internal static class Modkits
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002FF8 File Offset: 0x000011F8
		public static bool HasModKits(this Vehicle vehicle)
		{
			if (Modkits.__o__0.__p__2 == null)
			{
				Modkits.__o__0.__p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Modkits)));
			}
			Func<CallSite, object, bool> target = Modkits.__o__0.__p__2.Target;
			CallSite __p__ = Modkits.__o__0.__p__2;
			if (Modkits.__o__0.__p__1 == null)
			{
				Modkits.__o__0.__p__1 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.GreaterThan, typeof(Modkits), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, int, object> target2 = Modkits.__o__0.__p__1.Target;
			CallSite __p__2 = Modkits.__o__0.__p__1;
			if (Modkits.__o__0.__p__0 == null)
			{
				Modkits.__o__0.__p__0 = CallSite<Func<CallSite, object, Vehicle, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_NUM_MOD_KITS", new Type[] { typeof(int) }, typeof(Modkits), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, target2(__p__2, Modkits.__o__0.__p__0.Target(Modkits.__o__0.__p__0, NativeFunction.Natives, vehicle), 0));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003103 File Offset: 0x00001303
		public static bool HasModkitMod(this Vehicle vehicle, ModKitType modType)
		{
			return vehicle.GetModkitModCount(modType) > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003110 File Offset: 0x00001310
		public static int GetModkitModCount(this Vehicle vehicle, ModKitType modType)
		{
			vehicle.Mods.InstallModKit();
			if (Modkits.__o__2.__p__1 == null)
			{
				Modkits.__o__2.__p__1 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(Modkits)));
			}
			Func<CallSite, object, int> target = Modkits.__o__2.__p__1.Target;
			CallSite __p__ = Modkits.__o__2.__p__1;
			if (Modkits.__o__2.__p__0 == null)
			{
				Modkits.__o__2.__p__0 = CallSite<Func<CallSite, object, Vehicle, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_NUM_VEHICLE_MODS", new Type[] { typeof(int) }, typeof(Modkits), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, Modkits.__o__2.__p__0.Target(Modkits.__o__2.__p__0, NativeFunction.Natives, vehicle, (int)modType));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000031E0 File Offset: 0x000013E0
		public static int GetModkitModIndex(this Vehicle vehicle, ModKitType modType)
		{
			vehicle.Mods.InstallModKit();
			if (Modkits.__o__3.__p__1 == null)
			{
				Modkits.__o__3.__p__1 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(Modkits)));
			}
			Func<CallSite, object, int> target = Modkits.__o__3.__p__1.Target;
			CallSite __p__ = Modkits.__o__3.__p__1;
			if (Modkits.__o__3.__p__0 == null)
			{
				Modkits.__o__3.__p__0 = CallSite<Func<CallSite, object, Vehicle, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_VEHICLE_MOD", new Type[] { typeof(int) }, typeof(Modkits), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, Modkits.__o__3.__p__0.Target(Modkits.__o__3.__p__0, NativeFunction.Natives, vehicle, (int)modType));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000032B0 File Offset: 0x000014B0
		public static void SetModkitModIndex(this Vehicle vehicle, ModKitType modType, int value)
		{
			vehicle.Mods.InstallModKit();
			if (Modkits.__o__4.__p__0 == null)
			{
				Modkits.__o__4.__p__0 = CallSite<Action<CallSite, object, Vehicle, int, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_MOD", null, typeof(Modkits), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Modkits.__o__4.__p__0.Target(Modkits.__o__4.__p__0, NativeFunction.Natives, vehicle, (int)modType, value, false);
		}
		private static class __o__0
		{
			public static CallSite<Func<CallSite, object, Vehicle, object>> __p__0;
			public static CallSite<Func<CallSite, object, int, object>> __p__1;
			public static CallSite<Func<CallSite, object, bool>> __p__2;
		}

		private static class __o__2
		{
			public static CallSite<Func<CallSite, object, Vehicle, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, int>> __p__1;
		}

		private static class __o__3
		{
			public static CallSite<Func<CallSite, object, Vehicle, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, int>> __p__1;
		}

		private static class __o__4
		{
			public static CallSite<Action<CallSite, object, Vehicle, int, int, bool>> __p__0;
		}

	}
}
