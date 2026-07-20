using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x0200000E RID: 14
	public static class Audio
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002A50 File Offset: 0x00000C50
		public static int PlaySoundFromEntity(this Entity entity, string audioName, string audioRef, string audioBank)
		{
			if (Audio.__o__1.__p__1 == null)
			{
				Audio.__o__1.__p__1 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(int), typeof(Audio)));
			}
			Func<CallSite, object, int> target = Audio.__o__1.__p__1.Target;
			CallSite __p__ = Audio.__o__1.__p__1;
			if (Audio.__o__1.__p__0 == null)
			{
				Audio.__o__1.__p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_SOUND_ID", new Type[] { typeof(int) }, typeof(Audio), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null) }));
			}
			int newID = target(__p__, Audio.__o__1.__p__0.Target(Audio.__o__1.__p__0, NativeFunction.Natives));
			("Allocated Sound ID [" + newID.ToString() + "]").ToLog(LogLevel.DEBUG);
			Audio.usedSoundIds.Add(newID);
			if (string.IsNullOrEmpty(audioRef))
			{
				if (Audio.__o__1.__p__2 == null)
				{
					Audio.__o__1.__p__2 = CallSite<Action<CallSite, object, int, string, Entity, int, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "PLAY_SOUND_FROM_ENTITY", null, typeof(Audio), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				Audio.__o__1.__p__2.Target(Audio.__o__1.__p__2, NativeFunction.Natives, newID, audioName, entity, 0, 0, 0);
			}
			else
			{
				if (!string.IsNullOrEmpty(audioBank))
				{
					if (Audio.__o__1.__p__3 == null)
					{
						Audio.__o__1.__p__3 = CallSite<Action<CallSite, object, string, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "REQUEST_SCRIPT_AUDIO_BANK", null, typeof(Audio), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
						}));
					}
					Audio.__o__1.__p__3.Target(Audio.__o__1.__p__3, NativeFunction.Natives, audioBank, false);
				}
				if (Audio.__o__1.__p__4 == null)
				{
					Audio.__o__1.__p__4 = CallSite<Action<CallSite, object, int, string, Entity, string, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "PLAY_SOUND_FROM_ENTITY", null, typeof(Audio), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				Audio.__o__1.__p__4.Target(Audio.__o__1.__p__4, NativeFunction.Natives, newID, audioName, entity, audioRef, 0, 0);
			}
			return newID;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public static void StopSound(int soundId)
		{
			if (Audio.__o__2.__p__0 == null)
			{
				Audio.__o__2.__p__0 = CallSite<Action<CallSite, object, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "STOP_SOUND", null, typeof(Audio), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Audio.__o__2.__p__0.Target(Audio.__o__2.__p__0, NativeFunction.Natives, soundId);
			if (Audio.__o__2.__p__1 == null)
			{
				Audio.__o__2.__p__1 = CallSite<Action<CallSite, object, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "RELEASE_SOUND_ID", null, typeof(Audio), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Audio.__o__2.__p__1.Target(Audio.__o__2.__p__1, NativeFunction.Natives, soundId);
			("Released Sound ID [" + soundId.ToString() + "]").ToLog(LogLevel.DEBUG);
			Audio.usedSoundIds.Remove(soundId);
		}

		// Token: 0x04000006 RID: 6
		private static List<int> usedSoundIds = new List<int>();
		private static class __o__1
		{
			public static CallSite<Func<CallSite, object, object>> __p__0;
			public static CallSite<Func<CallSite, object, int>> __p__1;
			public static CallSite<Action<CallSite, object, int, string, Entity, int, int, int>> __p__2;
			public static CallSite<Action<CallSite, object, string, bool>> __p__3;
			public static CallSite<Action<CallSite, object, int, string, Entity, string, int, int>> __p__4;
		}

		private static class __o__2
		{
			public static CallSite<Action<CallSite, object, int>> __p__0;
			public static CallSite<Action<CallSite, object, int>> __p__1;
		}

	}
}
