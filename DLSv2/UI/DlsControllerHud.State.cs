using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DLSv2.Core;
using Rage;
using Rage.Native;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private static HashSet<string> GetActiveLightNames(ManagedVehicle vehicle)
		{
			HashSet<string> names = reusableActiveLights;
			names.Clear();
			foreach (LightModeInstance mode in vehicle.LightModes.Values)
			{
				if (mode.Enabled)
				{
					names.Add(Normalize(mode.BaseMode.Name));
				}
			}

			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values)
			{
				if (!group.Enabled)
				{
					continue;
				}
				string groupName = Normalize(group.BaseControlGroup.Name);
				names.Add(groupName);
				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						LightModeSelection selection = group.BaseControlGroup.Modes[index];
						names.Add(groupName + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
						if (selection.Modes != null)
						{
							foreach (string mode in selection.Modes)
							{
								string normalizedMode = Normalize(mode);
								names.Add(normalizedMode);
								names.Add(groupName + normalizedMode);
							}
						}
					}
				}
			}

			return names;
		}

		private static HashSet<string> GetActiveAudioNames(ManagedVehicle vehicle)
		{
			HashSet<string> names = reusableActiveAudio;
			names.Clear();
			foreach (AudioModeInstance mode in vehicle.AudioModes.Values)
			{
				if (mode.Enabled || mode.EnabledByTrigger)
				{
					names.Add(Normalize(mode.BaseMode.Name));
				}
			}

			foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values)
			{
				if (!group.Enabled)
				{
					continue;
				}
				string groupName = Normalize(group.BaseControlGroup.Name);
				names.Add(groupName);
				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						AudioModeSelection selection = group.BaseControlGroup.Modes[index];
						names.Add(groupName + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
						if (selection.Modes != null)
						{
							foreach (string mode in selection.Modes)
							{
								string normalizedMode = Normalize(mode);
								names.Add(normalizedMode);
								names.Add(groupName + normalizedMode);
							}
						}
					}
				}
			}

			return names;
		}

		private static SirenDisplay GetSirenDisplay(HashSet<string> activeAudio, ManagedVehicle vehicle, bool sirenOn, bool hornOn, bool manualOn)
		{
			if (manualOn)
			{
				return SirenDisplay.Off;
			}

			SirenDisplay controlGroupDisplay = GetSirenDisplayFromControlGroup(vehicle);
			if (controlGroupDisplay != SirenDisplay.Off)
			{
				return controlGroupDisplay;
			}

			SirenDisplay audioDisplay = GetSirenDisplayFromNames(activeAudio);
			if (audioDisplay != SirenDisplay.Off && (!hornOn || !ContainsAny(activeAudio, SirenHornTokens)))
			{
				return audioDisplay;
			}

			return sirenOn && !hornOn ? SirenDisplay.Wail : SirenDisplay.Off;
		}

		private static bool IsManualActive(ManagedVehicle vehicle, HashSet<string> activeAudio)
		{
			if (vehicle != null)
			{
				foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values)
				{
					if (!group.ManualingEnabled)
					{
						continue;
					}

					string groupName = Normalize(group.BaseControlGroup.Name);
					if (groupName == "HORN")
					{
						continue;
					}

					foreach (int index in group.ActiveIndexes)
					{
						if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
						{
							AudioModeSelection selection = group.BaseControlGroup.Modes[index];
							if (selection != null && ContainsAny(Normalize(selection.Hold), ManualTokens))
							{
								return true;
							}
						}
					}

					if (groupName == "SIREN" || groupName == "SIRENS")
					{
						return true;
					}
				}
			}

			return ContainsAny(activeAudio, ManualTokens) && !ContainsAny(activeAudio, CommandTokens);
		}

		private static bool IsSirenStandby(ManagedVehicle vehicle, SirenDisplay sirenDisplay, bool hornOn, bool manualOn)
		{
			if (vehicle == null || sirenDisplay != SirenDisplay.Off || hornOn || manualOn)
			{
				return false;
			}

			foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values)
			{
				string groupName = Normalize(group.BaseControlGroup.Name);
				if ((groupName == "SIREN" || groupName == "SIRENS") && !group.Enabled)
				{
					return true;
				}
			}

			return false;
		}

		private static SirenDisplay GetSirenDisplayFromControlGroup(ManagedVehicle vehicle)
		{
			if (vehicle == null)
			{
				return SirenDisplay.Off;
			}

			foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values)
			{
				if (!group.Enabled)
				{
					continue;
				}
				if (Normalize(group.BaseControlGroup.Name) != "SIREN")
				{
					continue;
				}

				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						SirenDisplay display = GetSirenDisplayFromNames(NormalizeNames(group.BaseControlGroup.Modes[index].Modes));
						if (display != SirenDisplay.Off)
						{
							return display;
						}
					}
				}
			}

			return SirenDisplay.Off;
		}

		private static SirenDisplay GetSirenDisplayFromNames(HashSet<string> names)
		{
			if (ContainsAny(names, Siren4Tokens))
			{
				return SirenDisplay.Ext2;
			}
			if (ContainsAny(names, Siren3Tokens))
			{
				return SirenDisplay.Ext1;
			}
			if (ContainsAny(names, Siren2Tokens))
			{
				return SirenDisplay.Yelp;
			}
			if (ContainsAny(names, Siren1Tokens))
			{
				return SirenDisplay.Wail;
			}

			return SirenDisplay.Off;
		}

		private static bool IsTakedownActive(ManagedVehicle vehicle)
		{
			foreach (LightModeInstance mode in vehicle.LightModes.Values)
			{
				if (mode.Enabled && MatchesAnyToken(Normalize(mode.BaseMode.Name), TakedownTokens))
				{
					return true;
				}
			}

			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values)
			{
				if (!group.Enabled)
				{
					continue;
				}

				bool hasSelectedMode = false;
				foreach (int index in group.ActiveIndexes)
				{
					if (index < 0 || index >= group.BaseControlGroup.Modes.Count)
					{
						continue;
					}

					LightModeSelection selection = group.BaseControlGroup.Modes[index];
					if (selection == null || selection.Modes == null)
					{
						continue;
					}

					foreach (string modeName in selection.Modes)
					{
						hasSelectedMode = true;
						if (MatchesAnyToken(Normalize(modeName), TakedownTokens))
						{
							return true;
						}
					}
				}

				// Some custom configurations use a semantic group name with an
				// empty selection. Do not let a broad group such as "Takedowns"
				// illuminate TKDWN while its selected mode is Alley or Scene.
				if (!hasSelectedMode && MatchesAnyToken(Normalize(group.BaseControlGroup.Name), TakedownTokens))
				{
					return true;
				}
			}

			return false;
		}

		private static int GetHeadlightIntensity(ManagedVehicle vehicle, HashSet<string> activeLights, out bool controlledByMode)
		{
			if (ContainsAny(activeLights, Intensity3Tokens))
			{
				controlledByMode = true;
				return 3;
			}
			if (ContainsAny(activeLights, Intensity2Tokens))
			{
				controlledByMode = true;
				return 2;
			}
			if (ContainsAny(activeLights, Intensity1Tokens))
			{
				controlledByMode = true;
				return 1;
			}

			controlledByMode = false;
			int now = Environment.TickCount;
			if (lastHeadlightRefresh != 0 && unchecked(now - lastHeadlightRefresh) < HeadlightRefreshInterval)
			{
				return cachedNativeHeadlightIntensity;
			}

			cachedNativeHeadlightIntensity = ReadVehicleHeadlightIntensity(vehicle);
			lastHeadlightRefresh = now;
			return cachedNativeHeadlightIntensity;
		}

		private static int ReadVehicleHeadlightIntensity(ManagedVehicle vehicle)
		{
			try
			{
				bool lightsOn = false;
				bool highBeamsOn = false;
				NativeFunction.Natives.GET_VEHICLE_LIGHTS_STATE(vehicle.Vehicle, ref lightsOn, ref highBeamsOn);
				if (highBeamsOn)
				{
					return 3;
				}
				return lightsOn ? 1 : 0;
			}
			catch
			{
				try
				{
					int lightsOn = 0;
					int highBeamsOn = 0;
					NativeFunction.Natives.GET_VEHICLE_LIGHTS_STATE(vehicle.Vehicle, ref lightsOn, ref highBeamsOn);
					if (highBeamsOn != 0)
					{
						return 3;
					}
					return lightsOn != 0 ? 1 : 0;
				}
				catch
				{
					return 0;
				}
			}
		}

		private static int GetLightStage(ManagedVehicle vehicle, HashSet<string> activeLights)
		{
			int stageFromGroup = GetStageFromControlGroups(vehicle);
			if (stageFromGroup > 0)
			{
				return stageFromGroup;
			}

			if (ContainsAny(activeLights, Stage3Tokens))
			{
				return 3;
			}
			if (ContainsAny(activeLights, Stage2Tokens))
			{
				return 2;
			}
			if (ContainsAny(activeLights, Stage1Tokens))
			{
				return 1;
			}

			return 0;
		}

		private static int GetStageFromControlGroups(ManagedVehicle vehicle)
		{
			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values)
			{
				if (!group.Enabled)
				{
					continue;
				}
				if (!IsStageControlGroupName(group.BaseControlGroup.Name))
				{
					continue;
				}

				int highestIndex = -1;
				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						LightModeSelection selection = group.BaseControlGroup.Modes[index];
						if (selection != null && selection.Modes != null && ContainsMatchingName(selection.Modes, IsStageModeName))
						{
							int stageFromNames = GetStageFromNames(selection.Modes);
							if (stageFromNames > 0)
							{
								return stageFromNames;
							}
							highestIndex = Math.Max(highestIndex, index);
						}
					}
				}

				if (highestIndex >= 0)
				{
					return ClampStage(highestIndex + 1);
				}
			}

			return 0;
		}

		private static bool IsStageControlGroupName(string name)
		{
			string normalized = Normalize(name);
			if (normalized.Contains("TAKEDOWN") || normalized.Contains("TAKE") || normalized == "TKD" || normalized == "TD")
			{
				return false;
			}
			if (normalized == "TA" || normalized.Contains("TRAFFIC") || normalized.Contains("ADVISOR") || normalized.Contains("ARROW"))
			{
				return false;
			}
			return normalized.Contains("STAGE") || normalized.Contains("LIGHTSTAGE") || normalized == "LIGHTS";
		}

		private static bool IsStageModeName(string name)
		{
			string normalized = Normalize(name);
			if (normalized.Contains("TAKEDOWN") || normalized.Contains("TAKE") || normalized == "TKD" || normalized == "TD")
			{
				return false;
			}
			return normalized.Contains("STAGE") || normalized == "S1" || normalized == "S2" || normalized == "S3" || normalized.Contains("CODE1") || normalized.Contains("CODE2") || normalized.Contains("CODE3");
		}

		private static int GetStageFromNames(IEnumerable<string> names)
		{
			HashSet<string> normalizedNames = NormalizeNames(names);
			if (ContainsAny(normalizedNames, Stage3ExactTokens))
			{
				return 3;
			}
			if (ContainsAny(normalizedNames, Stage2ExactTokens))
			{
				return 2;
			}
			if (ContainsAny(normalizedNames, Stage1ExactTokens))
			{
				return 1;
			}
			return 0;
		}

		private static TrafficAdvisorState GetTrafficAdvisorState(HashSet<string> activeLights)
		{
			HashSet<string> taNames = reusableTaNames;
			taNames.Clear();
			foreach (string name in activeLights)
			{
				if (IsTrafficAdvisorName(name))
				{
					taNames.Add(name);
				}
			}
			if (taNames.Count > 0)
			{
				if (ContainsAny(taNames, TaWarnTokens))
				{
					return TrafficAdvisorState.Warn;
				}
				if (ContainsAny(taNames, TaLeftTokens))
				{
					return TrafficAdvisorState.Left;
				}
				if (ContainsAny(taNames, TaRightTokens))
				{
					return TrafficAdvisorState.Right;
				}
				if (ContainsAny(taNames, TaSplitTokens))
				{
					return TrafficAdvisorState.Split;
				}
			}

			return taNames.Count > 0 ? TrafficAdvisorState.Warn : TrafficAdvisorState.Off;
		}

		private static bool IsTrafficAdvisorName(string value)
		{
			string normalized = value;
			if (string.IsNullOrEmpty(normalized))
			{
				return false;
			}
			if (normalized.Contains("TAKEDOWN") || normalized == "TD" || normalized == "TKD")
			{
				return false;
			}
			if (normalized == "TA" || normalized.Contains("TRAFFIC") || normalized.Contains("ADVISOR") || normalized.Contains("ARROW") || normalized.Contains("DIRECTIONAL"))
			{
				return true;
			}

			if (!normalized.StartsWith("TA", StringComparison.Ordinal) || normalized.Length <= 2)
			{
				return false;
			}

			string suffix = normalized.Substring(2);
			return MatchesAnyToken(suffix, TaWarnTokens) ||
				MatchesAnyToken(suffix, TaLeftTokens) ||
				MatchesAnyToken(suffix, TaRightTokens) ||
				MatchesAnyToken(suffix, TaSplitTokens);
		}

		private static bool IsLeftAlleyName(string value)
		{
			string normalized = value;
			return normalized == "LA" || normalized == "LAANDRA" || normalized == "LARA" || normalized == "LEFTALLEY" || normalized.Contains("LEFTALLEY");
		}

		private static bool IsRightAlleyName(string value)
		{
			string normalized = value;
			return normalized == "RA" || normalized == "LAANDRA" || normalized == "LARA" || normalized == "RIGHTALLEY" || normalized.Contains("RIGHTALLEY");
		}

		private static void ScanLightFlags(HashSet<string> activeLights, ref bool steadyBurnOn, ref bool standbyOn, ref bool blackoutOn, ref bool grilleOn, ref bool wigWagOn, ref bool leftAlleyOn, ref bool rightAlleyOn)
		{
			foreach (string value in activeLights)
			{
				if (!steadyBurnOn && MatchesAnyToken(value, SteadyBurnTokens))
				{
					steadyBurnOn = true;
				}
				if (!standbyOn && MatchesAnyToken(value, StandbyTokens))
				{
					standbyOn = true;
				}
				if (!blackoutOn && MatchesAnyToken(value, BlackoutTokens))
				{
					blackoutOn = true;
				}
				if (!grilleOn && MatchesAnyToken(value, GrilleTokens))
				{
					grilleOn = true;
				}
				if (!wigWagOn && MatchesAnyToken(value, WigWagTokens))
				{
					wigWagOn = true;
				}
				if (!leftAlleyOn && IsLeftAlleyName(value))
				{
					leftAlleyOn = true;
				}
				if (!rightAlleyOn && IsRightAlleyName(value))
				{
					rightAlleyOn = true;
				}
			}
		}

		private static bool MatchesAnyToken(string value, string[] tokens)
		{
			for (int i = 0; i < tokens.Length; i++)
			{
				if (MatchesToken(value, tokens[i]))
				{
					return true;
				}
			}
			return false;
		}

		private static bool MatchesToken(string value, string token)
		{
			if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(token))
			{
				return false;
			}
			if (string.Equals(value, token, StringComparison.Ordinal))
			{
				return true;
			}

			// Very short aliases such as TD, SB and S3 must not match arbitrary
			// words (for example LEFTDIRECTIONAL or TAILLIGHTS).
			return token.Length <= 3
				? value.EndsWith(token, StringComparison.Ordinal)
				: value.Contains(token);
		}

		private static bool ContainsAny(HashSet<string> values, string[] tokens)
		{
			foreach (string value in values)
			{
				if (MatchesAnyToken(value, tokens))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ContainsAnyActive(HashSet<string> activeLights, HashSet<string> activeAudio, string[] tokens)
		{
			return ContainsAny(activeLights, tokens) || ContainsAny(activeAudio, tokens);
		}

		private static bool ContainsAny(IEnumerable<string> values, string[] tokens)
		{
			foreach (string value in values)
			{
				if (MatchesAnyToken(value, tokens))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ContainsMatchingName(IEnumerable<string> values, Func<string, bool> predicate)
		{
			foreach (string value in values)
			{
				if (predicate(value))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ContainsAny(string normalizedValue, string[] tokens)
		{
			return MatchesAnyToken(normalizedValue, tokens);
		}

		private static HashSet<string> NormalizeNames(IEnumerable<string> values)
		{
			HashSet<string> normalized = reusableNormalizedNames;
			normalized.Clear();
			if (values == null)
			{
				return normalized;
			}
			foreach (string value in values)
			{
				normalized.Add(Normalize(value));
			}
			return normalized;
		}

		private static string Normalize(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			bool needsNormalization = false;
			for (int i = 0; i < value.Length; i++)
			{
				char c = value[i];
				if (c == '_' || c == '-' || c == ' ' || char.IsLower(c))
				{
					needsNormalization = true;
					break;
				}
			}
			return needsNormalization ? value.Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpperInvariant() : value;
		}

		private static bool IsShiftDown()
		{
			return IsKeyHeld(Keys.ShiftKey) || IsKeyHeld(Keys.LShiftKey) || IsKeyHeld(Keys.RShiftKey);
		}

		private static bool IsHotkeyDown(Keys key, KeyModifier modifier)
		{
			return key != Keys.None && IsModifierDown(modifier) && IsKeyHeld(key);
		}

		private static bool IsModifierDown(KeyModifier modifier)
		{
			switch (modifier)
			{
				case KeyModifier.None:
					return true;
				case KeyModifier.Shift:
					return IsShiftDown();
				case KeyModifier.Control:
					return IsKeyHeld(Keys.ControlKey) || IsKeyHeld(Keys.LControlKey) || IsKeyHeld(Keys.RControlKey);
				case KeyModifier.Alt:
					return IsKeyHeld(Keys.Menu) || IsKeyHeld(Keys.LMenu) || IsKeyHeld(Keys.RMenu);
				case KeyModifier.ControlShift:
					return IsModifierDown(KeyModifier.Control) && IsShiftDown();
				default:
					return false;
			}
		}

		private static bool IsPauseMenuActive()
		{
			return pauseMenuActive || Game.IsPaused || Game.Console.IsOpen;
		}

		private static bool IsNativePauseMenuActive()
		{
			try
			{
				return NativeFunction.Natives.IS_PAUSE_MENU_ACTIVE<bool>();
			}
			catch
			{
				return false;
			}
		}

		private static bool IsKeyHeld(Keys key)
		{
			return Game.IsKeyDown(key) || (GetAsyncKeyState((int)key) & 32768) != 0;
		}

		private static float Clamp(float value, float min, float max)
		{
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		private static int ClampStage(int value)
		{
			if (value < 0)
			{
				return 0;
			}
			if (value > 3)
			{
				return 3;
			}
			return value;
		}
	}
}
