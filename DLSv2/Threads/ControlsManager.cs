using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DLSv2.Utils;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Threads
{
	// Token: 0x02000029 RID: 41
	internal static class ControlsManager
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000830F File Offset: 0x0000650F
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00008307 File Offset: 0x00006507
		public static ICollection<Keys> PressedKeys { get; private set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000831E File Offset: 0x0000651E
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00008316 File Offset: 0x00006516
		public static bool IsTextboxOpen { get; private set; }

		// Token: 0x060000F0 RID: 240 RVA: 0x00008328 File Offset: 0x00006528
		public static bool RegisterInput(string inputName)
		{
			if (inputName == null)
			{
				return false;
			}
			inputName = inputName.Trim().ToUpper();
			if (!Settings.INI.DoesSectionExist(inputName))
			{
				Log.WriteDlsOnly("Input " + inputName + " is used in a config but is not defined in the INI", LogLevel.ERROR);
				return false;
			}
			if (ControlsManager.Inputs.ContainsKey(inputName))
			{
				return true;
			}
			ControlsInput input = new ControlsInput(inputName);
			if (input.Validate())
			{
				string.Format("Registered {0}", input).ToLog(LogLevel.INFO);
				ControlsManager.Inputs.Add(inputName, input);
				return true;
			}
			return false;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000083AC File Offset: 0x000065AC
		public static void Process()
		{
			for (;;)
			{
				GameFiber.Yield();
				if (PlayerManager.registeredKeys)
				{
					KeyboardState keyboardState = Game.GetKeyboardState();
					if (!Game.IsPaused && !Game.Console.IsOpen && keyboardState != null)
					{
						ControlsManager.PressedKeys = keyboardState.PressedKeys;
						if (ControlsManager.__o__11.__p__2 == null)
						{
							ControlsManager.__o__11.__p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(ControlsManager)));
						}
						Func<CallSite, object, bool> target = ControlsManager.__o__11.__p__2.Target;
						CallSite __p__ = ControlsManager.__o__11.__p__2;
						if (ControlsManager.__o__11.__p__1 == null)
						{
							ControlsManager.__o__11.__p__1 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(ControlsManager), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
							}));
						}
						Func<CallSite, object, int, object> target2 = ControlsManager.__o__11.__p__1.Target;
						CallSite __p__2 = ControlsManager.__o__11.__p__1;
						if (ControlsManager.__o__11.__p__0 == null)
						{
							ControlsManager.__o__11.__p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "UPDATE_ONSCREEN_KEYBOARD", new Type[] { typeof(int) }, typeof(ControlsManager), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null) }));
						}
						ControlsManager.IsTextboxOpen = target(__p__, target2(__p__2, ControlsManager.__o__11.__p__0.Target(ControlsManager.__o__11.__p__0, NativeFunction.Natives), 0));
						foreach (ControlsInput controlsInput in ControlsManager.Inputs.Values)
						{
							controlsInput.Process();
						}
					}
				}
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008530 File Offset: 0x00006730
		public static void ClearInputs()
		{
			foreach (ControlsInput controlsInput in ControlsManager.Inputs.Values)
			{
				controlsInput.RemoveAllSubscribers();
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00008584 File Offset: 0x00006784
		public static void PlayInputSound()
		{
			if (ControlsManager.__o__13.__p__0 == null)
			{
				ControlsManager.__o__13.__p__0 = CallSite<Action<CallSite, object, int, string, string, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "PLAY_SOUND_FRONTEND", null, typeof(ControlsManager), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			ControlsManager.__o__13.__p__0.Target(ControlsManager.__o__13.__p__0, NativeFunction.Natives, -1, Settings.AUDIONAME, Settings.AUDIOREF, true);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000861C File Offset: 0x0000681C
		public static void DisableControls()
		{
			foreach (GameControl control in Settings.DISABLEDCONTROLS)
			{
				if (ControlsManager.__o__14.__p__0 == null)
				{
					ControlsManager.__o__14.__p__0 = CallSite<Action<CallSite, object, int, int, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "DISABLE_CONTROL_ACTION", null, typeof(ControlsManager), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				ControlsManager.__o__14.__p__0.Target(ControlsManager.__o__14.__p__0, NativeFunction.Natives, 0, (int)control, true);
			}
		}

		// Token: 0x040000B8 RID: 184
		public static Dictionary<string, ControlsInput> Inputs = new Dictionary<string, ControlsInput>();

		// Token: 0x040000B9 RID: 185
		public static bool KeysLocked = false;
		private static class __o__11
		{
			public static CallSite<Func<CallSite, object, object>> __p__0;
			public static CallSite<Func<CallSite, object, int, object>> __p__1;
			public static CallSite<Func<CallSite, object, bool>> __p__2;
		}

		private static class __o__13
		{
			public static CallSite<Action<CallSite, object, int, string, string, bool>> __p__0;
		}

		private static class __o__14
		{
			public static CallSite<Action<CallSite, object, int, int, bool>> __p__0;
		}

	}
}
