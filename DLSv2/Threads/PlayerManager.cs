using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using DLSv2.Core;
using DLSv2.UI;
using DLSv2.Utils;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Attributes;
using Rage.ConsoleCommands.AutoCompleters;
using Rage.Native;

namespace DLSv2.Threads
{
	// Token: 0x0200002A RID: 42
	internal static class PlayerManager
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x000086CC File Offset: 0x000068CC
		internal static void MainLoop()
		{
			for (;;)
			{
				GameFiber.Yield();
				if (!Game.IsPaused && !Game.Console.IsOpen)
				{
					VehicleOwner.Process();
					Ped playerPed = Game.LocalPlayer.Character;
					if (playerPed.IsInAnyVehicle(false) && playerPed.CurrentVehicle.Driver == playerPed && playerPed.CurrentVehicle.GetDLS() != null)
					{
						Vehicle veh = playerPed.CurrentVehicle;
						VehicleOwner.AddPlayerVehicle(veh);
						ControlsManager.DisableControls();
						if (ManagedVehicle.ActivePlayerVehicle == null || PlayerManager.prevVehicle != veh)
						{
							ManagedVehicle.ActivePlayerVehicle = veh.GetManagedVehicle();
							PlayerManager.prevVehicle = veh;
							veh.IsInteriorLightOn = false;
							ManagedVehicle.ActivePlayerVehicle.UpdateLights();
							veh.IsSirenSilent = true;
							PlayerManager.registeredKeys = false;
						}
						if (!PlayerManager.registeredKeys)
						{
							ManagedVehicle.ActivePlayerVehicle.RegisterInputs();
							PlayerManager.registeredKeys = true;
						}
						if (!ManagedVehicle.ActivePlayerVehicle.SirenOn && !veh.IsSirenSilent)
						{
							ManagedVehicle.ActivePlayerVehicle.AudioControlGroups.First<KeyValuePair<string, AudioControlGroupInstance>>().Value.Toggle(0);
							ManagedVehicle.ActivePlayerVehicle.UpdateAudio();
						}
						else if (ManagedVehicle.ActivePlayerVehicle.SirenOn && veh.IsSirenSilent)
						{
							foreach (AudioControlGroupInstance audioControlGroupInstance in ManagedVehicle.ActivePlayerVehicle.AudioControlGroups.Values)
							{
								audioControlGroupInstance.Disable();
							}
							ManagedVehicle.ActivePlayerVehicle.UpdateAudio();
						}
						if (Settings.DEVMODE)
						{
							string controlGroups = "CGs: ";
							List<LightControlGroupInstance> cGs = ManagedVehicle.ActivePlayerVehicle.LightControlGroups.Values.ToList<LightControlGroupInstance>();
							foreach (LightControlGroupInstance cG in cGs)
							{
								if (cG.Enabled)
								{
									controlGroups = controlGroups + "~g~" + cG.BaseControlGroup.Name + " (";
									foreach (int modeIndex in cG.ActiveIndexes)
									{
										LightModeSelection lightModeSelection = cG.BaseControlGroup.Modes[modeIndex];
										List<string> cGModes = ((lightModeSelection != null) ? lightModeSelection.Modes : null);
										foreach (string mode in cG.BaseControlGroup.Modes[modeIndex].Modes)
										{
											controlGroups += mode;
											if (cGModes.IndexOf(mode) != cGModes.Count - 1)
											{
												controlGroups += " + ";
											}
										}
									}
									controlGroups += ")";
								}
								else
								{
									controlGroups = controlGroups + "~r~" + cG.BaseControlGroup.Name;
								}
								if (cGs.IndexOf(cG) != cGs.Count - 1)
								{
									controlGroups += "~w~~s~, ";
								}
							}
							if (PlayerManager.__o__2.__p__0 == null)
							{
								PlayerManager.__o__2.__p__0 = CallSite<Action<CallSite, object, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_TEXT_FONT", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							PlayerManager.__o__2.__p__0.Target(PlayerManager.__o__2.__p__0, NativeFunction.Natives, 4);
							if (PlayerManager.__o__2.__p__1 == null)
							{
								PlayerManager.__o__2.__p__1 = CallSite<Action<CallSite, object, float, float>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_TEXT_SCALE", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							PlayerManager.__o__2.__p__1.Target(PlayerManager.__o__2.__p__1, NativeFunction.Natives, 1f, 0.6f);
							if (PlayerManager.__o__2.__p__2 == null)
							{
								PlayerManager.__o__2.__p__2 = CallSite<Action<CallSite, object, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "BEGIN_TEXT_COMMAND_DISPLAY_TEXT", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							PlayerManager.__o__2.__p__2.Target(PlayerManager.__o__2.__p__2, NativeFunction.Natives, "STRING");
							if (PlayerManager.__o__2.__p__3 == null)
							{
								PlayerManager.__o__2.__p__3 = CallSite<Action<CallSite, object, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
								}));
							}
							PlayerManager.__o__2.__p__3.Target(PlayerManager.__o__2.__p__3, NativeFunction.Natives, controlGroups);
							if (PlayerManager.__o__2.__p__4 == null)
							{
								PlayerManager.__o__2.__p__4 = CallSite<Action<CallSite, object, int, int>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "END_TEXT_COMMAND_DISPLAY_TEXT", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							PlayerManager.__o__2.__p__4.Target(PlayerManager.__o__2.__p__4, NativeFunction.Natives, 0, 0);
						}
						DlsControllerHud.Draw(ManagedVehicle.ActivePlayerVehicle);
						if (PlayerManager.__o__2.__p__7 == null)
						{
							PlayerManager.__o__2.__p__7 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(PlayerManager), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
						}
						Func<CallSite, object, bool> target = PlayerManager.__o__2.__p__7.Target;
						CallSite __p__ = PlayerManager.__o__2.__p__7;
						bool brakelights = Settings.BRAKELIGHTS;
						object obj;
						if (brakelights)
						{
							if (PlayerManager.__o__2.__p__6 == null)
							{
								PlayerManager.__o__2.__p__6 = CallSite<Func<CallSite, bool, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.BinaryOperationLogical, ExpressionType.And, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
								}));
							}
							Func<CallSite, bool, object, object> target2 = PlayerManager.__o__2.__p__6.Target;
							CallSite __p__2 = PlayerManager.__o__2.__p__6;
							bool flag = brakelights;
							if (PlayerManager.__o__2.__p__5 == null)
							{
								PlayerManager.__o__2.__p__5 = CallSite<Func<CallSite, object, Vehicle, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "IS_VEHICLE_STOPPED", new Type[] { typeof(bool) }, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
								}));
							}
							obj = target2(__p__2, flag, PlayerManager.__o__2.__p__5.Target(PlayerManager.__o__2.__p__5, NativeFunction.Natives, veh));
						}
						else
						{
							obj = brakelights;
						}
						if (target(__p__, obj))
						{
							if (PlayerManager.__o__2.__p__8 == null)
							{
								PlayerManager.__o__2.__p__8 = CallSite<Action<CallSite, object, Vehicle, bool>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SET_VEHICLE_BRAKE_LIGHTS", null, typeof(PlayerManager), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							PlayerManager.__o__2.__p__8.Target(PlayerManager.__o__2.__p__8, NativeFunction.Natives, veh, true);
						}
					}
					else if (PlayerManager.registeredKeys)
					{
						ControlsManager.ClearInputs();
						PlayerManager.registeredKeys = false;
						DlsControllerHud.Draw(null);
					}
					else
					{
						DlsControllerHud.Draw(null);
					}
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00008DDC File Offset: 0x00006FDC
		[ConsoleCommand]
		private static void DebugCurrentModes(bool showConditionsDetail = true)
		{
			if (ManagedVehicle.ActivePlayerVehicle == null)
			{
				"No current managed DLS vehicle".ToLog(LogLevel.ERROR);
				return;
			}
			if (!ManagedVehicle.ActivePlayerVehicle.Vehicle)
			{
				"Current managed DLS vehicle is invalid".ToLog(LogLevel.ERROR);
			}
			ManagedVehicle.ActivePlayerVehicle.Vehicle.DebugCurrentModes(showConditionsDetail);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00008E28 File Offset: 0x00007028
		[ConsoleCommand]
		private static void DebugCurrentModesAll(bool showConditionsDetail = true)
		{
			foreach (ManagedVehicle managedVehicle in Entrypoint.ManagedVehicles.Values)
			{
				if (managedVehicle.Vehicle)
				{
					managedVehicle.Vehicle.DebugCurrentModes(showConditionsDetail);
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00008E94 File Offset: 0x00007094
		[ConsoleCommand]
		private static void DebugCurrentModesForVehicle([ConsoleCommandParameter(AutoCompleterType = typeof(ConsoleCommandAutoCompleterVehicle))] Vehicle vehicle, bool showConditionsDetail = true)
		{
			if (!vehicle)
			{
				"No valid vehicle specified".ToLog(LogLevel.ERROR);
				return;
			}
			if (vehicle.GetDLS() == null)
			{
				"Selected vehicle is not managed by DLS".ToLog(LogLevel.ERROR);
				return;
			}
			vehicle.DebugCurrentModes(showConditionsDetail);
		}

		// Token: 0x040000BC RID: 188
		private static Vehicle prevVehicle;

		// Token: 0x040000BD RID: 189
		public static bool registeredKeys;
		private static class __o__2
		{
			public static CallSite<Action<CallSite, object, int>> __p__0;
			public static CallSite<Action<CallSite, object, float, float>> __p__1;
			public static CallSite<Action<CallSite, object, string>> __p__2;
			public static CallSite<Action<CallSite, object, string>> __p__3;
			public static CallSite<Action<CallSite, object, int, int>> __p__4;
			public static CallSite<Func<CallSite, object, Vehicle, object>> __p__5;
			public static CallSite<Func<CallSite, bool, object, object>> __p__6;
			public static CallSite<Func<CallSite, object, bool>> __p__7;
			public static CallSite<Action<CallSite, object, Vehicle, bool>> __p__8;
		}

	}
}
