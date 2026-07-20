using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x02000015 RID: 21
	public static class Paint
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00003348 File Offset: 0x00001548
		public static ValueTuple<int, int> GetColors(this Vehicle vehicle)
		{
			if (Paint.__o__0.__p__0 == null)
			{
				Paint.__o__0.__p__0 = CallSite<__A_00001200<CallSite, object, Vehicle, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "GET_VEHICLE_COLOURS", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			int primary = 0;
			int secondary = 0;
			Paint.__o__0.__p__0.Target(Paint.__o__0.__p__0, NativeFunction.Natives, vehicle, ref primary, ref secondary);
			return new ValueTuple<int, int>(primary, secondary);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000033D8 File Offset: 0x000015D8
		public static void SetColors(this Vehicle vehicle, int primaryColorCode, int secondaryColorCode)
		{
			if (Paint.__o__1.__p__0 == null)
			{
				Paint.__o__1.__p__0 = CallSite<Action<CallSite, object, Vehicle, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_COLOURS", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Paint.__o__1.__p__0.Target(Paint.__o__1.__p__0, NativeFunction.Natives, vehicle, primaryColorCode, secondaryColorCode);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000345A File Offset: 0x0000165A
		public static void SetPrimaryColor(this Vehicle vehicle, int primaryColorCode)
		{
			vehicle.SetColors(primaryColorCode, vehicle.GetColors().Item2);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000346E File Offset: 0x0000166E
		public static void SetSecondaryColor(this Vehicle vehicle, int secondaryColorCode)
		{
			vehicle.SetColors(vehicle.GetColors().Item1, secondaryColorCode);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003484 File Offset: 0x00001684
		public static ValueTuple<int, int> GetExtraColors(this Vehicle vehicle)
		{
			if (Paint.__o__4.__p__0 == null)
			{
				Paint.__o__4.__p__0 = CallSite<__A_00001200<CallSite, object, Vehicle, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "GET_VEHICLE_EXTRA_COLOURS", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			int pearl = 0;
			int wheel = 0;
			Paint.__o__4.__p__0.Target(Paint.__o__4.__p__0, NativeFunction.Natives, vehicle, ref pearl, ref wheel);
			return new ValueTuple<int, int>(pearl, wheel);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003514 File Offset: 0x00001714
		public static void SetExtraColors(this Vehicle vehicle, int pearlescentColorCode, int wheelColorCode)
		{
			if (Paint.__o__5.__p__0 == null)
			{
				Paint.__o__5.__p__0 = CallSite<Action<CallSite, object, Vehicle, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_EXTRA_COLOURS", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Paint.__o__5.__p__0.Target(Paint.__o__5.__p__0, NativeFunction.Natives, vehicle, pearlescentColorCode, wheelColorCode);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003596 File Offset: 0x00001796
		public static void SetPearlescentColor(this Vehicle vehicle, int pearlescentColorCode)
		{
			vehicle.SetExtraColors(pearlescentColorCode, vehicle.GetExtraColors().Item2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000035AA File Offset: 0x000017AA
		public static void SetWheelColor(this Vehicle vehicle, int wheelColorCode)
		{
			vehicle.SetExtraColors(vehicle.GetExtraColors().Item1, wheelColorCode);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000035C0 File Offset: 0x000017C0
		public static int GetColor5(this Vehicle vehicle)
		{
			if (Paint.__o__8.__p__0 == null)
			{
				Paint.__o__8.__p__0 = CallSite<__A_00000200<CallSite, object, Vehicle, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "GET_VEHICLE_EXTRA_COLOUR_5", new Type[] { typeof(bool) }, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			int color = 0;
			Paint.__o__8.__p__0.Target(Paint.__o__8.__p__0, NativeFunction.Natives, vehicle, ref color);
			return color;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000364C File Offset: 0x0000184C
		public static void SetColor5(this Vehicle vehicle, int colorCode)
		{
			if (Paint.__o__9.__p__0 == null)
			{
				Paint.__o__9.__p__0 = CallSite<Action<CallSite, object, Vehicle, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_EXTRA_COLOUR_5", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Paint.__o__9.__p__0.Target(Paint.__o__9.__p__0, NativeFunction.Natives, vehicle, colorCode);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000036C4 File Offset: 0x000018C4
		public static int GetColor6(this Vehicle vehicle)
		{
			if (Paint.__o__10.__p__0 == null)
			{
				Paint.__o__10.__p__0 = CallSite<__A_00000200<CallSite, object, Vehicle, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "GET_VEHICLE_EXTRA_COLOUR_6", new Type[] { typeof(bool) }, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			int color = 0;
			Paint.__o__10.__p__0.Target(Paint.__o__10.__p__0, NativeFunction.Natives, vehicle, ref color);
			return color;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003750 File Offset: 0x00001950
		public static void SetColor6(this Vehicle vehicle, int colorCode)
		{
			if (Paint.__o__11.__p__0 == null)
			{
				Paint.__o__11.__p__0 = CallSite<Action<CallSite, object, Vehicle, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_EXTRA_COLOUR_6", null, typeof(Paint), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Paint.__o__11.__p__0.Target(Paint.__o__11.__p__0, NativeFunction.Natives, vehicle, colorCode);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000037C8 File Offset: 0x000019C8
		public static void SetPaint(this Vehicle vehicle, int paintSlot, int colorCode)
		{
			switch (paintSlot)
			{
			case 1:
				vehicle.SetPrimaryColor(colorCode);
				return;
			case 2:
				vehicle.SetSecondaryColor(colorCode);
				return;
			case 3:
				vehicle.SetPearlescentColor(colorCode);
				return;
			case 4:
				vehicle.SetWheelColor(colorCode);
				return;
			case 6:
				vehicle.SetColor5(colorCode);
				return;
			case 7:
				vehicle.SetColor6(colorCode);
				return;
			}
			string.Format("Paint slot {0} is invalid. Must be one of 1, 2, 3, 4, 6, 7.", paintSlot).ToLog(LogLevel.ERROR);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003844 File Offset: 0x00001A44
		public static int GetPaint(this Vehicle vehicle, int paintSlot)
		{
			switch (paintSlot)
			{
			case 1:
				return vehicle.GetColors().Item1;
			case 2:
				return vehicle.GetColors().Item2;
			case 3:
				return vehicle.GetExtraColors().Item1;
			case 4:
				return vehicle.GetExtraColors().Item2;
			case 6:
				return vehicle.GetColor5();
			case 7:
				return vehicle.GetColor6();
			}
			string.Format("Paint slot {0} is invalid. Must be one of 1, 2, 3, 4, 6, 7.", paintSlot).ToLog(LogLevel.ERROR);
			return -1;
		}
		private static class __o__0
		{
			public static CallSite<__A_00001200<CallSite, object, Vehicle, int, int>> __p__0;
		}

		private static class __o__1
		{
			public static CallSite<Action<CallSite, object, Vehicle, int, int>> __p__0;
		}

		private static class __o__4
		{
			public static CallSite<__A_00001200<CallSite, object, Vehicle, int, int>> __p__0;
		}

		private static class __o__5
		{
			public static CallSite<Action<CallSite, object, Vehicle, int, int>> __p__0;
		}

		private static class __o__8
		{
			public static CallSite<__A_00000200<CallSite, object, Vehicle, int>> __p__0;
		}

		private static class __o__9
		{
			public static CallSite<Action<CallSite, object, Vehicle, int>> __p__0;
		}

		private static class __o__10
		{
			public static CallSite<__A_00000200<CallSite, object, Vehicle, int>> __p__0;
		}

		private static class __o__11
		{
			public static CallSite<Action<CallSite, object, Vehicle, int>> __p__0;
		}

	}
}
