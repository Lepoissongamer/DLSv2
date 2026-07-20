using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DLSv2.Core;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x0200001F RID: 31
	internal static class DLSExtensions
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00005FC4 File Offset: 0x000041C4
		internal static ManagedVehicle GetManagedVehicle(this Vehicle veh)
		{
			if (!veh)
			{
				return null;
			}
			ManagedVehicle managedVehicle;
			if (Entrypoint.ManagedVehicles.TryGetValue(veh, out managedVehicle))
			{
				return managedVehicle;
			}
			managedVehicle = new ManagedVehicle(veh);
			Entrypoint.ManagedVehicles.Add(veh, managedVehicle);
			return managedVehicle;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006000 File Offset: 0x00004200
		internal static DLSModel GetDLS(this Vehicle veh)
		{
			if (!veh)
			{
				return null;
			}
			DLSModel dlsModel;
			if (!Entrypoint.DLSModels.TryGetValue(veh.Model, out dlsModel))
			{
				return null;
			}
			return dlsModel;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00006030 File Offset: 0x00004230
		public static LightMode GetEmptyMode(this Vehicle veh)
		{
			SirenSetting defaultSirenSetting = veh.GetDefaultSirenSetting();
			defaultSirenSetting.LeftTailLightSequencer = new SequencerWrapper("00000000000000000000000000000000");
			defaultSirenSetting.RightHeadLightSequencer = new SequencerWrapper("00000000000000000000000000000000");
			defaultSirenSetting.LeftTailLightSequencer = new SequencerWrapper("00000000000000000000000000000000");
			defaultSirenSetting.RightTailLightSequencer = new SequencerWrapper("00000000000000000000000000000000");
			foreach (SirenEntry sirenEntry in defaultSirenSetting.Sirens)
			{
				sirenEntry.Rotation.Sequence = new Sequencer("00000000000000000000000000000000");
				sirenEntry.Flashiness.Sequence = new Sequencer("00000000000000000000000000000000");
			}
			return new LightMode
			{
				Name = "DLS_EMPTY_MODE",
				SirenSettings = defaultSirenSetting
			};
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000060DC File Offset: 0x000042DC
		internal static SirenSetting GetDefaultSirenSetting(this Vehicle veh)
		{
			EmergencyLighting defaultEl = veh.DefaultEmergencyLighting ?? DLSExtensions.blankEL;
			return new SirenSetting
			{
				TimeMultiplier = defaultEl.TimeMultiplier,
				LightFalloffMax = defaultEl.LightFalloffMax,
				LightFalloffExponent = defaultEl.LightFalloffExponent,
				LightInnerConeAngle = defaultEl.LightInnerConeAngle,
				LightOuterConeAngle = defaultEl.LightOuterConeAngle,
				LightOffset = defaultEl.LightOffset,
				TextureHash = new uint?(defaultEl.TextureHash),
				SequencerBPM = defaultEl.SequencerBpm,
				UseRealLights = defaultEl.UseRealLights,
				LeftHeadLightSequencer = new SequencerWrapper(defaultEl.LeftHeadLightSequence),
				LeftHeadLightMultiples = defaultEl.LeftHeadLightMultiples,
				RightHeadLightSequencer = new SequencerWrapper(defaultEl.RightHeadLightSequence),
				RightHeadLightMultiples = defaultEl.RightHeadLightMultiples,
				LeftTailLightSequencer = new SequencerWrapper(defaultEl.LeftTailLightSequence),
				LeftTailLightMultiples = defaultEl.LeftTailLightMultiples,
				RightTailLightSequencer = new SequencerWrapper(defaultEl.RightTailLightSequence),
				RightTailLightMultiples = defaultEl.RightTailLightMultiples,
				Sirens = Enumerable.Range(0, EmergencyLighting.MaxLights).Select(delegate(int i)
				{
					EmergencyLight light = ((i < defaultEl.Lights.Length) ? defaultEl.Lights[i] : DLSExtensions.blankEL.Lights[0]);
					return new SirenEntry(new int[] { i + 1 })
					{
						LightColor = new Color?(light.Color),
						Intensity = light.Intensity,
						LightGroup = light.LightGroup,
						Rotate = light.Rotate,
						Scale = light.Scale,
						ScaleFactor = light.ScaleFactor,
						Flash = light.Flash,
						SpotLight = light.SpotLight,
						CastShadows = light.CastShadows,
						Light = light.Light,
						Rotation = new LightDetailEntry
						{
							DeltaDeg = new float?(light.RotationDelta),
							StartDeg = new float?(light.RotationStart),
							Speed = light.RotationSpeed,
							Sequence = new Sequencer(light.RotationSequence),
							Multiples = light.RotationMultiples,
							Direction = light.RotationDirection,
							SyncToBPM = light.RotationSynchronizeToBpm
						},
						Flashiness = new LightDetailEntry
						{
							DeltaDeg = new float?(light.FlashinessDelta),
							StartDeg = new float?(light.FlashinessStart),
							Speed = light.FlashinessSpeed,
							Sequence = new Sequencer(light.FlashinessSequence),
							Multiples = light.FlashinessMultiples,
							Direction = light.FlashinessDirection,
							SyncToBPM = light.FlashinessSynchronizeToBpm
						},
						Corona = new CoronaEntry
						{
							CoronaIntensity = light.CoronaIntensity,
							CoronaSize = light.CoronaSize,
							CoronaPull = light.CoronaPull,
							CoronaFaceCamera = light.CoronaFaceCamera
						}
					};
				}).ToArray<SirenEntry>()
			};
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000062A8 File Offset: 0x000044A8
		public static EmergencyLighting GetDLSEmergencyLighting(this Vehicle vehicle)
		{
			if (!vehicle)
			{
				return null;
			}
			uint key = vehicle.Handle.Value;
			string name = "DLS_" + key.ToString("X");
			EmergencyLighting elFromPool;
			EmergencyLighting eL;
			if (Entrypoint.ELUsedPool.TryGetValue(key, out elFromPool))
			{
				eL = elFromPool;
			}
			else if (Entrypoint.ELAvailablePool.Count > 0)
			{
				eL = Entrypoint.ELAvailablePool[0];
				Entrypoint.ELAvailablePool.Remove(eL);
				eL.Name = name;
				string.Concat(new string[]
				{
					"Allocated \"",
					eL.Name,
					"\" (now \"",
					key.ToString(),
					"\") EL from Available Pool"
				}).ToLog(LogLevel.DEBUG);
			}
			else if (EmergencyLighting.GetByName(name) != null)
			{
				eL = EmergencyLighting.GetByName(name);
				("Allocated \"" + eL.Name + "\" EL from Game Memory").ToLog(LogLevel.DEBUG);
			}
			else
			{
				eL = new EmergencyLighting();
				eL.Name = name;
				("Created \"" + eL.Name + "\" EL").ToLog(LogLevel.DEBUG);
			}
			if (!Entrypoint.ELUsedPool.ContainsKey(key))
			{
				Entrypoint.ELUsedPool.Add(key, eL);
			}
			return eL;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000063DC File Offset: 0x000045DC
		public static void ApplyLightModes(this ManagedVehicle managedVehicle, List<LightMode> modes)
		{
			if (managedVehicle == null)
			{
				return;
			}
			Vehicle vehicle = managedVehicle.Vehicle;
			if (!vehicle)
			{
				return;
			}
			managedVehicle.extendedSequences.Clear();
			EmergencyLighting eL = managedVehicle.eL;
			SirenApply.ApplySirenSettingsToEmergencyLighting(managedVehicle.EmptyMode.SirenSettings, eL);
			bool shouldYield = false;
			Dictionary<int, bool> extras = new Dictionary<int, bool>();
			Animation anim = null;
			Dictionary<int, int> paints = new Dictionary<int, int>();
			new Dictionary<int, string>();
			foreach (LightMode mode in modes)
			{
				if (mode.ApplyDefaultSirenSettings && vehicle.DefaultEmergencyLighting != null)
				{
					eL.Copy(vehicle.DefaultEmergencyLighting);
				}
				if (mode.SirenSettings != null)
				{
					foreach (SirenEntry siren in mode.SirenSettings.Sirens)
					{
						LightDetailEntry flashiness = siren.Flashiness;
						bool flag;
						if (flashiness == null)
						{
							flag = null != null;
						}
						else
						{
							Sequencer sequence = flashiness.Sequence;
							flag = ((sequence != null) ? sequence.Sequence : null) != null;
						}
						if (flag)
						{
							foreach (int sirenID in siren.sirenIDs)
							{
								managedVehicle.extendedSequences.Remove(sirenID);
							}
						}
					}
					SirenApply.ApplySirenSettingsToEmergencyLighting(mode.SirenSettings, eL);
				}
				foreach (KeyValuePair<int, string> seq in mode.StandardSequences)
				{
					int i = seq.Key - 1;
					if (i < eL.Lights.Length)
					{
						eL.Lights[i].FlashinessSequence = seq.Value;
					}
					managedVehicle.extendedSequences.Remove(seq.Key);
				}
				foreach (KeyValuePair<int, string> seq2 in mode.ExtendedSequences)
				{
					managedVehicle.extendedSequences[seq2.Key] = seq2.Value;
				}
				foreach (Extra extra in mode.Extra)
				{
					extras[extra.ID] = extra.Enabled;
				}
				foreach (ModKit kit in mode.ModKits)
				{
					if (vehicle.HasModkitMod(kit.Type) && vehicle.GetModkitModCount(kit.Type) > kit.Index)
					{
						vehicle.SetModkitModIndex(kit.Type, kit.Index);
					}
				}
				if (mode.Animation != null)
				{
					anim = mode.Animation;
				}
				foreach (PaintJob paint in mode.PaintJobs)
				{
					paints[paint.PaintSlot] = paint.ColorCode;
				}
				if (mode.Yield != null)
				{
					shouldYield = mode.Yield.Enabled;
				}
				if (mode.Indicators != null)
				{
					string text = mode.Indicators.ToLower();
					if (!(text == "off"))
					{
						if (!(text == "rightonly"))
						{
							if (!(text == "leftonly"))
							{
								if (text == "both")
								{
									managedVehicle.IndStatus = VehicleIndicatorLightsStatus.Both;
								}
							}
							else
							{
								managedVehicle.IndStatus = VehicleIndicatorLightsStatus.LeftOnly;
							}
						}
						else
						{
							managedVehicle.IndStatus = VehicleIndicatorLightsStatus.RightOnly;
						}
					}
					else
					{
						managedVehicle.IndStatus = VehicleIndicatorLightsStatus.Off;
					}
					managedVehicle.Vehicle.IndicatorLightsStatus = managedVehicle.IndStatus;
				}
				managedVehicle.LightModes[mode.Name].Enabled = true;
			}
			float? newTimeMultiplier = SyncManager.GetAdjustedMultiplier(vehicle, eL.TimeMultiplier);
			if (newTimeMultiplier != null)
			{
				eL.TimeMultiplier = newTimeMultiplier.Value;
			}
			foreach (KeyValuePair<int, bool> extra2 in extras.OrderByDescending((KeyValuePair<int, bool> e) => e.Value))
			{
				if (vehicle.HasExtra(extra2.Key))
				{
					if (!managedVehicle.ManagedExtras.ContainsKey(extra2.Key))
					{
						managedVehicle.ManagedExtras[extra2.Key] = vehicle.IsExtraEnabled(extra2.Key);
					}
					vehicle.SetExtra(extra2.Key, extra2.Value);
				}
			}
			foreach (int extra3 in managedVehicle.ManagedExtras.Keys.ToArray<int>())
			{
				if (!extras.ContainsKey(extra3))
				{
					if (vehicle.HasExtra(extra3))
					{
						vehicle.SetExtra(extra3, managedVehicle.ManagedExtras[extra3]);
					}
					managedVehicle.ManagedExtras.Remove(extra3);
				}
			}
			if (managedVehicle.ActiveAnim != anim)
			{
				if (managedVehicle.ActiveAnim != null)
				{
					vehicle.StopAnim(managedVehicle.ActiveAnim);
				}
				if (anim != null)
				{
					GameFiber.StartNew(delegate
					{
						vehicle.LoadAndPlayAnim(anim);
					});
				}
				managedVehicle.ActiveAnim = anim;
			}
			foreach (KeyValuePair<int, int> paint2 in paints)
			{
				if (!managedVehicle.ManagedPaint.ContainsKey(paint2.Key))
				{
					managedVehicle.ManagedPaint[paint2.Key] = vehicle.GetPaint(paint2.Key);
				}
				vehicle.SetPaint(paint2.Key, paint2.Value);
			}
			foreach (int paint3 in managedVehicle.ManagedPaint.Keys.ToArray<int>())
			{
				if (!paints.ContainsKey(paint3))
				{
					vehicle.SetPaint(paint3, managedVehicle.ManagedPaint[paint3]);
					managedVehicle.ManagedPaint.Remove(paint3);
				}
			}
			if (managedVehicle.extendedSequences.Count > 0)
			{
				managedVehicle.ProcessExtendedSequences(true);
			}
			vehicle.ShouldVehiclesYieldToThisVehicle = shouldYield;
			managedVehicle.Vehicle.EmergencyLightingOverride = eL;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00006B30 File Offset: 0x00004D30
		internal static void DebugCurrentModes(this Vehicle vehicle, bool showConditions = true)
		{
			if (vehicle == null)
			{
				"Vehicle is null".ToLog(LogLevel.ERROR);
				return;
			}
			ManagedVehicle managedVehicle = vehicle.GetManagedVehicle();
			if (managedVehicle == null)
			{
				"Vehicle is not a managed vehicle".ToLog(LogLevel.ERROR);
				return;
			}
			"".ToLog(LogLevel.DEVMODE);
			"--------------------------------------------------------------------------------".ToLog(LogLevel.DEVMODE);
			string.Format("Active modes for managed DLS vehicle {0} - {1}", managedVehicle.Vehicle.Model.Name, managedVehicle.VehicleHandle).ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			string.Format("Is Player Vehicle: {0}", managedVehicle.Vehicle.IsPlayerVehicle()).ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"Light Control Groups:".ToLog(LogLevel.DEVMODE);
			foreach (KeyValuePair<string, LightControlGroupInstance> cg in managedVehicle.LightControlGroups)
			{
				string modes = "";
				foreach (int modeIndex in cg.Value.ActiveIndexes)
				{
					modes += string.Join(" + ", cg.Value.BaseControlGroup.Modes[modeIndex].Modes);
				}
				string.Concat(new string[]
				{
					"  ",
					DLSExtensions.boolToCheck(cg.Value.Enabled),
					"\t",
					cg.Key,
					": (",
					string.Join<int>(" + ", cg.Value.ActiveIndexes),
					") = ",
					modes
				}).ToLog(LogLevel.DEVMODE);
			}
			"".ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"Vanilla Settings:".ToLog(LogLevel.DEVMODE);
			("  " + DLSExtensions.boolToCheck(vehicle.IsSirenOn) + "  IsSirenOn").ToLog(LogLevel.DEVMODE);
			("  " + DLSExtensions.boolToCheck(vehicle.IsSirenSilent) + "  IsSirenSilent").ToLog(LogLevel.DEVMODE);
			("  " + DLSExtensions.boolToCheck(vehicle.ShouldVehiclesYieldToThisVehicle) + "  ShouldYield").ToLog(LogLevel.DEVMODE);
			"DLS:".ToLog(LogLevel.DEVMODE);
			("  " + DLSExtensions.boolToCheck(managedVehicle.LightsOn) + "  DLS LightsOn").ToLog(LogLevel.DEVMODE);
			("  " + DLSExtensions.boolToCheck(managedVehicle.SirenOn) + "  DLS SirenOn").ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"Light Modes:".ToLog(LogLevel.DEVMODE);
			foreach (KeyValuePair<string, LightModeInstance> slm in managedVehicle.LightModes)
			{
				string modeName = slm.Key;
				bool enabled = slm.Value.Enabled || slm.Value.EnabledByTrigger;
				LightMode mode = slm.Value.BaseMode;
				("  " + DLSExtensions.boolToCheck(enabled) + "  " + modeName).ToLog(LogLevel.DEVMODE);
				if (showConditions && mode.Triggers != null && mode.Triggers.NestedConditions.Count > 0)
				{
					bool triggers = mode.Triggers.GetInstance(managedVehicle).LastTriggered;
					("       " + DLSExtensions.boolToCheck(triggers) + "  Triggers:").ToLog(LogLevel.DEVMODE);
					DLSExtensions.logNestedConditions(managedVehicle, mode.Triggers, 5);
				}
				if (showConditions && mode.Requirements != null && mode.Requirements.NestedConditions.Count > 0)
				{
					bool reqs = mode.Requirements.GetInstance(managedVehicle).LastTriggered;
					("       " + DLSExtensions.boolToCheck(reqs) + "  Requirements:").ToLog(LogLevel.DEVMODE);
					DLSExtensions.logNestedConditions(managedVehicle, mode.Requirements, 5);
				}
			}
			"".ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
			"Active Light Modes:".ToLog(LogLevel.DEVMODE);
			foreach (KeyValuePair<string, LightModeInstance> mode2 in managedVehicle.LightModes.Where((KeyValuePair<string, LightModeInstance> x) => x.Value.Enabled))
			{
				("  " + mode2.Key).ToLog(LogLevel.DEVMODE);
			}
			"".ToLog(LogLevel.DEVMODE);
			"--------------------------------------------------------------------------------".ToLog(LogLevel.DEVMODE);
			"".ToLog(LogLevel.DEVMODE);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000704C File Offset: 0x0000524C
		private static string boolToCheck(bool state)
		{
			if (!state)
			{
				return "[ ]";
			}
			return "[x]";
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000705C File Offset: 0x0000525C
		private static void logNestedConditions(ManagedVehicle mv, GroupConditions group, int level = 0)
		{
			string indent = new string(' ', 2 * level);
			foreach (BaseCondition condition in group.NestedConditions)
			{
				BaseCondition.ConditionInstance inst = condition.GetInstance(mv);
				string updateInfo = ((inst.TimeSinceUpdate == CachedGameTime.GameTime) ? "never" : string.Format("{0} ms ago", inst.TimeSinceUpdate));
				string.Concat(new string[]
				{
					indent,
					" - ",
					DLSExtensions.boolToCheck(inst.LastTriggered),
					" ",
					condition.GetType().Name,
					" (",
					updateInfo,
					")"
				}).ToLog(LogLevel.DEVMODE);
				GroupConditions subGroup = condition as GroupConditions;
				if (subGroup != null)
				{
					DLSExtensions.logNestedConditions(mv, subGroup, level + 1);
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000715C File Offset: 0x0000535C
		// Note: this type is marked as 'beforefieldinit'.
		static DLSExtensions()
		{
			EmergencyLighting emergencyLighting;
			if ((emergencyLighting = EmergencyLighting.GetByName("DLS_EMPTY_LIGHTING_DO_NOT_EDIT")) == null)
			{
				(emergencyLighting = new EmergencyLighting()).Name = "DLS_EMPTY_LIGHTING_DO_NOT_EDIT";
			}
			DLSExtensions.blankEL = emergencyLighting;
		}

		// Token: 0x04000096 RID: 150
		private static EmergencyLighting blankEL;
	}
}
