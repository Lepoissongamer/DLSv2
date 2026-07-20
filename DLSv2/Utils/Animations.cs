using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using DLSv2.Core;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x0200000D RID: 13
	public static class Animations
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000024F8 File Offset: 0x000006F8
		public static void SetAnimSpeed(this Vehicle vehicle, string animDict, string animName, float speed)
		{
			if (Animations.__o__0.__p__0 == null)
			{
				Animations.__o__0.__p__0 = CallSite<Action<CallSite, object, Vehicle, string, string, float>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_ENTITY_ANIM_SPEED", null, typeof(Animations), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Animations.__o__0.__p__0.Target(Animations.__o__0.__p__0, NativeFunction.Natives, vehicle, animDict, animName, speed);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002588 File Offset: 0x00000788
		public static bool PlayAnim(this Vehicle vehicle, string animDict, string animName, float blend, bool loop, bool keepLastFrame, float startPos = 0f, int flags = 0)
		{
			if (Animations.__o__1.__p__1 == null)
			{
				Animations.__o__1.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Animations)));
			}
			Func<CallSite, object, bool> target = Animations.__o__1.__p__1.Target;
			CallSite __p__ = Animations.__o__1.__p__1;
			if (Animations.__o__1.__p__0 == null)
			{
				Animations.__o__1.__p__0 = CallSite<Func<CallSite, object, Vehicle, string, string, float, bool, bool, bool, float, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "PLAY_ENTITY_ANIM", new Type[] { typeof(bool) }, typeof(Animations), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, Animations.__o__1.__p__0.Target(Animations.__o__1.__p__0, NativeFunction.Natives, vehicle, animName, animDict, blend, loop, keepLastFrame, false, startPos, flags));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026A4 File Offset: 0x000008A4
		public static bool LoadAndPlayAnim(this Vehicle vehicle, AnimationDictionary animDict, string animName, float blend, bool loop, bool keepLastFrame, float startPos = 0f, int flags = 0)
		{
			if (!animDict.IsLoaded)
			{
				if (Animations.__o__2.__p__2 == null)
				{
					Animations.__o__2.__p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Animations), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				Func<CallSite, object, bool> target = Animations.__o__2.__p__2.Target;
				CallSite __p__ = Animations.__o__2.__p__2;
				if (Animations.__o__2.__p__1 == null)
				{
					Animations.__o__2.__p__1 = CallSite<Func<CallSite, object, object>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.Not, typeof(Animations), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
				}
				Func<CallSite, object, object> target2 = Animations.__o__2.__p__1.Target;
				CallSite __p__2 = Animations.__o__2.__p__1;
				if (Animations.__o__2.__p__0 == null)
				{
					Animations.__o__2.__p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "DOES_ANIM_DICT_EXIST", new Type[] { typeof(bool) }, typeof(Animations), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				if (target(__p__, target2(__p__2, Animations.__o__2.__p__0.Target(Animations.__o__2.__p__0, NativeFunction.Natives, animDict.Name))))
				{
					return false;
				}
				animDict.LoadAndWait();
			}
			return vehicle.PlayAnim(animDict.Name, animName, blend, loop, keepLastFrame, startPos, flags);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000027E0 File Offset: 0x000009E0
		public static bool LoadAndPlayAnim(this Vehicle vehicle, Animation anim)
		{
			bool flag = vehicle.LoadAndPlayAnim(anim.AnimDict, anim.AnimName, anim.BlendDelta, anim.Loop, anim.StayInLastFrame, anim.StartPhase, anim.Flags);
			if (anim.Speed != null)
			{
				GameFiber.StartNew(delegate
				{
					vehicle.SetAnimSpeed(anim.AnimDict, anim.AnimName, anim.Speed.Value);
				});
			}
			return flag;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002888 File Offset: 0x00000A88
		public static bool StopAnim(this Vehicle vehicle, string animDict, string animName, float blend = 4f)
		{
			if (Animations.__o__4.__p__1 == null)
			{
				Animations.__o__4.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Animations)));
			}
			Func<CallSite, object, bool> target = Animations.__o__4.__p__1.Target;
			CallSite __p__ = Animations.__o__4.__p__1;
			if (Animations.__o__4.__p__0 == null)
			{
				Animations.__o__4.__p__0 = CallSite<Func<CallSite, object, Vehicle, string, string, float, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "STOP_ENTITY_ANIM", new Type[] { typeof(bool) }, typeof(Animations), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, Animations.__o__4.__p__0.Target(Animations.__o__4.__p__0, NativeFunction.Natives, vehicle, animName, animDict, blend));
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002962 File Offset: 0x00000B62
		public static bool StopAnim(this Vehicle vehicle, Animation anim)
		{
			return vehicle.StopAnim(anim.AnimDict, anim.AnimName, anim.BlendDelta);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000297C File Offset: 0x00000B7C
		public static bool IsAnimEventActive(this Vehicle vehicle, uint eventHash)
		{
			if (Animations.__o__6.__p__1 == null)
			{
				Animations.__o__6.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Animations)));
			}
			Func<CallSite, object, bool> target = Animations.__o__6.__p__1.Target;
			CallSite __p__ = Animations.__o__6.__p__1;
			if (Animations.__o__6.__p__0 == null)
			{
				Animations.__o__6.__p__0 = CallSite<Func<CallSite, object, Vehicle, uint, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "HAS_ANIM_EVENT_FIRED", new Type[] { typeof(bool) }, typeof(Animations), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, Animations.__o__6.__p__0.Target(Animations.__o__6.__p__0, NativeFunction.Natives, vehicle, eventHash));
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A40 File Offset: 0x00000C40
		public static bool IsAnimEventActive(this Vehicle vehicle, string eventName)
		{
			return vehicle.IsAnimEventActive(Game.GetHashKey(eventName));
		}
		private static class __o__0
		{
			public static CallSite<Action<CallSite, object, Vehicle, string, string, float>> __p__0;
		}

		private static class __o__1
		{
			public static CallSite<Func<CallSite, object, Vehicle, string, string, float, bool, bool, bool, float, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__2
		{
			public static CallSite<Func<CallSite, object, string, object>> __p__0;
			public static CallSite<Func<CallSite, object, object>> __p__1;
			public static CallSite<Func<CallSite, object, bool>> __p__2;
		}

		private static class __o__4
		{
			public static CallSite<Func<CallSite, object, Vehicle, string, string, float, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__6
		{
			public static CallSite<Func<CallSite, object, Vehicle, uint, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

	}
}
