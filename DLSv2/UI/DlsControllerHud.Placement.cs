using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DLSv2.Utils;
using Rage;
using RAGENativeUI;
using RAGENativeUI.Elements;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private sealed class HudPlacement
		{
			internal float X;
			internal float Y;
			internal float Scale;
		}

		private static readonly Dictionary<string, HudPlacement> HudPlacements =
			new Dictionary<string, HudPlacement>(StringComparer.OrdinalIgnoreCase);

		private static void EnsurePlacementLoaded()
		{
			if (placementLoaded)
			{
				return;
			}

			selectedHudUi = ReadHudUiSetting();
			LoadHudPlacements();
			HudPlacement savedPlacement;
			if (HudPlacements.TryGetValue(selectedHudUi, out savedPlacement))
			{
				ApplyHudPlacement(savedPlacement);
			}
			else
			{
				hudScale = Clamp(ReadFloatSetting(HudScaleKey, DefaultHudScale), MinHudScale, MaxHudScale);
				hudX = ReadFloatSetting(HudXKey, -1f);
				hudY = ReadFloatSetting(HudYKey, -1f);
				if (hudX == -1f && hudY == -1f)
				{
					SetDefaultHudPlacement();
				}
				StoreCurrentHudPlacement();
			}
			editKey = ReadKeySetting(HudEditKeyKey, Keys.F10);
			toggleKey = ReadKeySetting(HudToggleKeyKey, Keys.Oemcomma);
			toggleModifier = ReadModifierSetting(HudToggleModifierKey, KeyModifier.Control);
			hudVisible = ReadBoolSetting(HudVisibleKey, true);
			placementLoaded = true;
			placementNeedsClamp = true;
		}

		private static void LoadHudPlacements()
		{
			HudPlacements.Clear();
			string raw = Settings.INI.ReadString(SettingsSection, HudPlacementsKey, string.Empty);
			if (string.IsNullOrWhiteSpace(raw))
			{
				return;
			}

			foreach (string entry in raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] values = entry.Split(',');
				float x;
				float y;
				float scale;
				if (values.Length != 4 ||
					!TryParseInvariantFloat(values[1], out x) ||
					!TryParseInvariantFloat(values[2], out y) ||
					!TryParseInvariantFloat(values[3], out scale))
				{
					continue;
				}

				string uiName;
				try
				{
					uiName = UiInstallation.GetReplacementUiName(Uri.UnescapeDataString(values[0]));
				}
				catch (UriFormatException)
				{
					continue;
				}

				if (AvailableHudUis.Any((availableUi) => string.Equals(availableUi, uiName, StringComparison.OrdinalIgnoreCase)))
				{
					HudPlacements[uiName] = new HudPlacement
					{
						X = x,
						Y = y,
						Scale = Clamp(scale, MinHudScale, MaxHudScale)
					};
				}
			}
		}

		private static bool TryParseInvariantFloat(string raw, out float value)
		{
			return float.TryParse(raw, System.Globalization.NumberStyles.Float,
				System.Globalization.CultureInfo.InvariantCulture, out value);
		}

		private static void ApplyHudPlacement(HudPlacement placement)
		{
			hudX = placement.X;
			hudY = placement.Y;
			hudScale = Clamp(placement.Scale, MinHudScale, MaxHudScale);
			placementNeedsClamp = true;
		}

		private static void StoreCurrentHudPlacement()
		{
			if (string.IsNullOrEmpty(selectedHudUi))
			{
				return;
			}

			HudPlacements[selectedHudUi] = new HudPlacement
			{
				X = GetResolvedHudX(),
				Y = GetResolvedHudY(),
				Scale = hudScale
			};
		}

		private static void SetDefaultHudPlacement()
		{
			hudScale = DefaultHudScale;
			hudX = screenWidth - GetHudTextureWidth() * hudScale;
			hudY = screenHeight - GetHudTextureHeight() * hudScale;
			placementNeedsClamp = true;
		}

		private static string SerializeHudPlacements()
		{
			return string.Join(";", HudPlacements
				.OrderBy((pair) => pair.Key, StringComparer.OrdinalIgnoreCase)
				.Select((pair) => string.Join(",", new[]
				{
					Uri.EscapeDataString(pair.Key),
					pair.Value.X.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
					pair.Value.Y.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
					pair.Value.Scale.ToString("R", System.Globalization.CultureInfo.InvariantCulture)
				})).ToArray());
		}

		private static string ReadHudUiSetting()
		{
			string raw = UiInstallation.GetReplacementUiName(Settings.INI.ReadString(SettingsSection, HudUiKey, DefaultHudUi));
			return AvailableHudUis.Any((x) => string.Equals(x, raw, StringComparison.OrdinalIgnoreCase)) ? raw : DefaultHudUi;
		}

		private static float ReadFloatSetting(string key, float defaultValue)
		{
			string raw = Settings.INI.ReadString(SettingsSection, key, defaultValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
			float result;
			if (float.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out result))
			{
				return result;
			}
			return defaultValue;
		}

		private static bool ReadBoolSetting(string key, bool defaultValue)
		{
			string raw = Settings.INI.ReadString(SettingsSection, key, defaultValue.ToString());
			bool result;
			if (bool.TryParse(raw, out result))
			{
				return result;
			}
			return defaultValue;
		}

		private static Keys ReadKeySetting(string key, Keys defaultValue)
		{
			string raw = Settings.INI.ReadString(SettingsSection, key, defaultValue.ToString());
			Keys result;
			if (Enum.TryParse(raw, true, out result))
			{
				return result;
			}
			return defaultValue;
		}

		private static KeyModifier ReadModifierSetting(string key, KeyModifier defaultValue)
		{
			string raw = Settings.INI.ReadString(SettingsSection, key, defaultValue.ToString());
			if (string.Equals(raw, "Ctrl", StringComparison.OrdinalIgnoreCase))
			{
				raw = KeyModifier.Control.ToString();
			}
			KeyModifier result;
			if (Enum.TryParse(raw, true, out result))
			{
				return result;
			}
			return defaultValue;
		}

		private static void ProcessPlacementInput()
		{
			if (IsPauseMenuActive())
			{
				return;
			}

			bool editKeyDown = editKey != Keys.None && Game.IsKeyDown(editKey);
			if (editKeyDown && !editKeyWasDown)
			{
				editMode = !editMode;
				if (!editMode)
				{
					SavePlacement();
				}
				SetEditMenuVisible(editMode);
				("DLS legacy HUD edit mode " + (editMode ? "enabled" : "disabled")).ToLog(LogLevel.INFO);
			}
			editKeyWasDown = editKeyDown;

			if (!editMode)
			{
				ProcessEditMenu();
				return;
			}

			bool positionEditActive = IsPositionEditActive();
			bool changed = false;
			float moveStep = IsShiftDown() ? 8f : 2f;
			float scaleStep = IsShiftDown() ? 0.04f : 0.01f;

			if (positionEditActive && IsKeyHeld(Keys.Left))
			{
				hudX = GetResolvedHudX() - moveStep;
				changed = true;
			}
			if (positionEditActive && IsKeyHeld(Keys.Right))
			{
				hudX = GetResolvedHudX() + moveStep;
				changed = true;
			}
			if (positionEditActive && IsKeyHeld(Keys.Up))
			{
				hudY = GetResolvedHudY() - moveStep;
				changed = true;
			}
			if (positionEditActive && IsKeyHeld(Keys.Down))
			{
				hudY = GetResolvedHudY() + moveStep;
				changed = true;
			}
			if (positionEditActive && (IsKeyHeld(Keys.Add) || IsKeyHeld(Keys.Oemplus)))
			{
				hudScale = Clamp(hudScale + scaleStep, MinHudScale, MaxHudScale);
				changed = true;
			}
			if (positionEditActive && (IsKeyHeld(Keys.Subtract) || IsKeyHeld(Keys.OemMinus)))
			{
				hudScale = Clamp(hudScale - scaleStep, MinHudScale, MaxHudScale);
				changed = true;
			}

			if (changed)
			{
				hudX = Clamp(GetResolvedHudX(), -GetHudTextureWidth() * hudScale + 30f, screenWidth - 30f);
				hudY = Clamp(GetResolvedHudY(), -GetHudTextureHeight() * hudScale + 30f, screenHeight - 30f);
				placementNeedsClamp = true;
				savePending = true;
				saveCooldown = 30;
			}

			if (savePending && saveCooldown-- <= 0)
			{
				SavePlacement();
			}

			ProcessEditMenu();
			if (IsPositionEditActive())
			{
				if (!hudVisible)
				{
					SetHudVisibility(true, true);
				}
			}
		}

		private static void ProcessHudToggleInput()
		{
			if (IsPauseMenuActive())
			{
				toggleKeyWasDown = false;
				return;
			}

			bool toggleKeyDown = IsHotkeyDown(toggleKey, toggleModifier);
			if (toggleKeyDown && !toggleKeyWasDown)
			{
				SetHudVisibility(!hudVisible, true);
			}
			toggleKeyWasDown = toggleKeyDown;
		}

		private static void SetHudVisibility(bool visible, bool save)
		{
			if (hudVisible == visible)
			{
				if (hudVisibilityItem != null && hudVisibilityItem.Checked != visible)
				{
					hudVisibilityItem.Checked = visible;
				}
				return;
			}

			hudVisible = visible;
			if (hudVisibilityItem != null && hudVisibilityItem.Checked != visible)
			{
				hudVisibilityItem.Checked = visible;
			}
			MarkStateDirty();
			("DLS siren UI " + (hudVisible ? "shown" : "hidden")).ToLog(LogLevel.INFO);
			if (save)
			{
				SavePlacement();
			}
		}

		private static void EnsureEditMenu()
		{
			if (editMenuPool != null)
			{
				return;
			}

			editMenuPool = new MenuPool();
			editMenu = new UIMenu("DLS UI", "SETTINGS");
			editMenu.MouseControlsEnabled = false;
			editMenuPool.Add(editMenu);

			List<dynamic> hudUis = AvailableHudUis.Select((x) => (dynamic)x).ToList();
			int selectedIndex = Math.Max(0, Array.FindIndex(AvailableHudUis, (x) => string.Equals(x, selectedHudUi, StringComparison.OrdinalIgnoreCase)));
			hudVisibilityItem = new UIMenuCheckboxItem("Siren UI", hudVisible, "Enables or disables the siren interface.");
			uiSelectionItem = new UIMenuListItem("UI", hudUis, selectedIndex);
			coordinatesItem = new UIMenuItem("Position");
			scaleItem = new UIMenuItem("Scale");

			editMenu.AddItem(hudVisibilityItem);
			editMenu.AddItem(uiSelectionItem);
			positionMenu = editMenuPool.AddSubMenu(editMenu, "Move Siren UI");
			positionMenu.MouseControlsEnabled = false;
			ConfigurePositionMenuControls();
			UIMenuItem instructionsItem = new UIMenuItem("Arrow keys: move | - / +: resize",
				"Hold Shift to move or resize faster.");
			instructionsItem.Enabled = false;
			instructionsItem.Skipped = true;
			positionMenu.AddItem(instructionsItem);
			positionMenu.AddItem(coordinatesItem);
			positionMenu.AddItem(scaleItem);
			editMenu.OnCheckboxChange += OnEditMenuCheckboxChange;
			editMenu.OnListChange += OnEditMenuListChange;
			UpdateEditMenuItems();
			editMenu.RefreshIndex();
			positionMenu.RefreshIndex();
		}

		private static void ConfigurePositionMenuControls()
		{
			positionMenu.ResetKey(Common.MenuControls.Up);
			positionMenu.ResetKey(Common.MenuControls.Down);
			positionMenu.ResetKey(Common.MenuControls.Left);
			positionMenu.ResetKey(Common.MenuControls.Right);
		}

		private static void OnEditMenuCheckboxChange(UIMenu sender, UIMenuCheckboxItem checkboxItem, bool isChecked)
		{
			if (checkboxItem == hudVisibilityItem)
			{
				SetHudVisibility(isChecked, true);
			}
		}

		private static void OnEditMenuListChange(UIMenu sender, UIMenuListItem listItem, int newIndex)
		{
			if (listItem != uiSelectionItem || newIndex < 0 || newIndex >= AvailableHudUis.Length)
			{
				return;
			}

			string nextUi = AvailableHudUis[newIndex];
			if (string.Equals(selectedHudUi, nextUi, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			StoreCurrentHudPlacement();
			lock (SyncRoot)
			{
				selectedHudUi = nextUi;
				HudPlacement placement;
				if (HudPlacements.TryGetValue(selectedHudUi, out placement))
				{
					ApplyHudPlacement(placement);
				}
				else
				{
					SetDefaultHudPlacement();
					StoreCurrentHudPlacement();
				}
				ReloadTextures();
			}
			SetHudVisibility(true, false);
			savePending = true;
			saveCooldown = 1;
		}

		private static void SetEditMenuVisible(bool visible)
		{
			EnsureEditMenu();
			editMenu.Visible = visible;
			positionMenu.Visible = false;
			UpdateEditMenuItems();
		}

		private static void ProcessEditMenu()
		{
			EnsureEditMenu();
			if (IsPositionEditActive())
			{
				ConfigurePositionMenuControls();
			}
			if (editMode)
			{
				UpdateEditMenuItems();
			}
			editMenuPool.ProcessMenus();
		}

		private static void UpdateEditMenuContext(DLSv2.Core.ManagedVehicle vehicle)
		{
			EnsureEditMenu();
			if (vehicle != null && vehicle.Vehicle)
			{
				editMenu.SubtitleText = "SETTINGS";
				return;
			}

			Ped player = Game.LocalPlayer.Character;
			if (player == null || !player || !player.IsInAnyVehicle(false))
			{
				editMenu.SubtitleText = "~r~NOT IN A DLS VEHICLE";
				return;
			}

			Vehicle currentVehicle = player.CurrentVehicle;
			if (currentVehicle == null || !currentVehicle || currentVehicle.GetDLS() == null)
			{
				editMenu.SubtitleText = "~r~NOT IN A DLS VEHICLE";
				return;
			}

			editMenu.SubtitleText = "~o~YOU MUST DRIVE THE DLS VEHICLE";
		}

		private static void UpdateEditMenuItems()
		{
			if (coordinatesItem == null || scaleItem == null)
			{
				return;
			}

			float resolvedX = GetResolvedHudX();
			float resolvedY = GetResolvedHudY();
			if (resolvedX == lastMenuHudX && resolvedY == lastMenuHudY && hudScale == lastMenuHudScale)
			{
				return;
			}

			lastMenuHudX = resolvedX;
			lastMenuHudY = resolvedY;
			lastMenuHudScale = hudScale;
			coordinatesItem.RightLabel = string.Format(System.Globalization.CultureInfo.InvariantCulture, "X {0:0} / Y {1:0}", resolvedX, resolvedY);
			scaleItem.RightLabel = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}", hudScale);
		}

		private static bool IsSapphireUi()
		{
			return UiInstallation.IsSapphireUi(selectedHudUi);
		}

		private static bool IsSoundOffUi()
		{
			return UiInstallation.IsSoundOffUi(selectedHudUi);
		}

		private static bool IsCoreSUi()
		{
			return UiInstallation.IsCoreSUi(selectedHudUi);
		}

		private static bool IsSmartControllerUi()
		{
			return UiInstallation.IsSmartControllerUi(selectedHudUi);
		}

		private static float GetHudTextureWidth()
		{
			if (IsSmartControllerUi())
			{
				return SmartControllerTextureWidth;
			}
			if (IsCoreSUi())
			{
				return CoreSTextureWidth;
			}
			if (IsSoundOffUi())
			{
				return SoundOffTextureWidth;
			}
			return IsSapphireUi() ? SapphireTextureWidth : TextureWidth;
		}

		private static float GetHudTextureHeight()
		{
			if (IsSmartControllerUi())
			{
				return SmartControllerTextureHeight;
			}
			if (IsCoreSUi())
			{
				return CoreSTextureHeight;
			}
			if (IsSoundOffUi())
			{
				return SoundOffTextureHeight;
			}
			return IsSapphireUi() ? SapphireTextureHeight : TextureHeight;
		}

		private static bool IsPositionEditActive()
		{
			return positionMenu != null && positionMenu.Visible;
		}

		private static void ReloadTextures()
		{
			lock (SyncRoot)
			{
				texturesLoaded = false;
				texturesFailed = false;
				sapphireTextureSet = null;
				sapphireLayout = null;
				soundOffTextureSet = null;
				soundOffLayout = null;
				coreSTextureSet = null;
				coreSLayout = null;
				smartControllerTextureSet = null;
				smartControllerLayout = null;
				placementNeedsClamp = true;
				EnsureTexturesLoadedLocked();
			}
		}

		private static float GetResolvedHudX()
		{
			return hudX;
		}

		private static float GetResolvedHudY()
		{
			return hudY;
		}

		private static void ClampHudPlacementToScreen()
		{
			float hudWidth = GetHudTextureWidth() * hudScale;
			float hudHeight = GetHudTextureHeight() * hudScale;
			float minX = Math.Min(0f, -hudWidth + PlacementVisibleEdge);
			float minY = Math.Min(0f, -hudHeight + PlacementVisibleEdge);
			float maxX = Math.Max(0f, screenWidth - PlacementVisibleEdge);
			float maxY = Math.Max(0f, screenHeight - PlacementVisibleEdge);

			hudX = Clamp(GetResolvedHudX(), minX, maxX);
			hudY = Clamp(GetResolvedHudY(), minY, maxY);
		}

		private static void SavePlacement()
		{
			try
			{
				StoreCurrentHudPlacement();
				SaveIniValues("Plugins\\DLS.ini", SettingsSection, new Dictionary<string, string>
				{
					{ HudXKey, GetResolvedHudX().ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudYKey, GetResolvedHudY().ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudScaleKey, hudScale.ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudToggleKeyKey, toggleKey.ToString() },
					{ HudToggleModifierKey, toggleModifier.ToString() },
					{ HudUiKey, selectedHudUi },
					{ HudVisibleKey, hudVisible.ToString() },
					{ HudPlacementsKey, SerializeHudPlacements() }
				});
				savePending = false;
				saveCooldown = 0;
			}
			catch (Exception e)
			{
				("Failed to save DLS legacy HUD placement: " + e.Message).ToLog(LogLevel.ERROR);
			}
		}

		private static void SaveIniValues(string path, string section, Dictionary<string, string> values)
		{
			List<string> lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
			int sectionStart = -1;
			int sectionEnd = lines.Count;

			for (int i = 0; i < lines.Count; i++)
			{
				string trimmed = lines[i].Trim();
				if (trimmed.StartsWith("[") && trimmed.EndsWith("]", StringComparison.Ordinal))
				{
					string name = trimmed.Substring(1, trimmed.Length - 2);
					if (string.Equals(name, section, StringComparison.OrdinalIgnoreCase))
					{
						sectionStart = i;
						sectionEnd = lines.Count;
					}
					else if (sectionStart >= 0)
					{
						sectionEnd = i;
						break;
					}
				}
			}

			if (sectionStart < 0)
			{
				if (lines.Count > 0 && !string.IsNullOrWhiteSpace(lines[lines.Count - 1]))
				{
					lines.Add(string.Empty);
				}
				lines.Add("[" + section + "]");
				sectionStart = lines.Count - 1;
				sectionEnd = lines.Count;
			}

			foreach (KeyValuePair<string, string> pair in values)
			{
				bool updated = false;
				for (int i = sectionStart + 1; i < sectionEnd; i++)
				{
					string trimmed = lines[i].Trim();
					if (trimmed.StartsWith(";", StringComparison.Ordinal) || trimmed.StartsWith("#", StringComparison.Ordinal))
					{
						continue;
					}
					int equalsIndex = trimmed.IndexOf('=');
					if (equalsIndex < 0)
					{
						continue;
					}
					string key = trimmed.Substring(0, equalsIndex).Trim();
					if (string.Equals(key, pair.Key, StringComparison.OrdinalIgnoreCase))
					{
						lines[i] = pair.Key + "=" + pair.Value;
						updated = true;
						break;
					}
				}
				if (!updated)
				{
					lines.Insert(sectionEnd, pair.Key + "=" + pair.Value);
					sectionEnd++;
				}
			}

			string directory = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
			{
				Directory.CreateDirectory(directory);
			}
			File.WriteAllLines(path, lines.ToArray());
		}
	}
}
