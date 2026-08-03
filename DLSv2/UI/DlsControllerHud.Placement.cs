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
		private static void EnsurePlacementLoaded()
		{
			if (placementLoaded)
			{
				return;
			}

			hudScale = Clamp(ReadFloatSetting(HudScaleKey, DefaultHudScale), MinHudScale, MaxHudScale);
			selectedHudUi = ReadHudUiSetting();
			hudX = ReadFloatSetting(HudXKey, -1f);
			hudY = ReadFloatSetting(HudYKey, -1f);
			if (hudX == -1f && hudY == -1f)
			{
				hudX = screenWidth - GetHudTextureWidth() * hudScale;
				hudY = screenHeight - GetHudTextureHeight() * hudScale;
			}
			editKey = ReadKeySetting(HudEditKeyKey, Keys.F10);
			toggleKey = ReadKeySetting(HudToggleKeyKey, Keys.Oemcomma);
			toggleModifier = ReadModifierSetting(HudToggleModifierKey, KeyModifier.Control);
			hudVisible = ReadBoolSetting(HudVisibleKey, true);
			placementLoaded = true;
			placementNeedsClamp = true;
		}

		private static string ReadHudUiSetting()
		{
			string raw = Settings.INI.ReadString(SettingsSection, HudUiKey, DefaultHudUi);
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
				mouseDragging = false;
				mouseScaling = false;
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
				mouseDragging = false;
				mouseScaling = false;
				ProcessEditMenu();
				return;
			}

			bool positionEditActive = IsPositionEditActive();
			bool changed = positionEditActive && ProcessPlacementMouse();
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
				hudVisible = !hudVisible;
				if (!hudVisible)
				{
					if (editMode)
					{
						SavePlacement();
					}
					editMode = false;
					mouseDragging = false;
					mouseScaling = false;
					if (editMenu != null)
					{
						editMenu.Visible = false;
					}
				}
				("DLS legacy HUD " + (hudVisible ? "shown" : "hidden")).ToLog(LogLevel.INFO);
				SavePlacement();
			}
			toggleKeyWasDown = toggleKeyDown;
		}

		private static void EnsureEditMenu()
		{
			if (editMenuPool != null)
			{
				return;
			}

			editMenuPool = new MenuPool();
			editMenu = new UIMenu("DLS UI", "Edit mode");
			editMenuPool.Add(editMenu);

			List<dynamic> hudUis = AvailableHudUis.Select((x) => (dynamic)x).ToList();
			int selectedIndex = Math.Max(0, Array.FindIndex(AvailableHudUis, (x) => string.Equals(x, selectedHudUi, StringComparison.OrdinalIgnoreCase)));
			uiSelectionItem = new UIMenuListItem("UI", hudUis, selectedIndex);
			coordinatesItem = new UIMenuItem("Coordinates");
			scaleItem = new UIMenuItem("Scale");

			editMenu.AddItem(uiSelectionItem);
			positionMenu = editMenuPool.AddSubMenu(editMenu, "Edit position");
			ConfigurePositionMenuControls();
			positionMenu.AddItem(coordinatesItem);
			positionMenu.AddItem(scaleItem);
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

			lock (SyncRoot)
			{
				selectedHudUi = nextUi;
				ReloadTextures();
			}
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
			if (editMode)
			{
				UpdateEditMenuItems();
			}
			editMenuPool.ProcessMenus();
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

		private static float GetHudTextureWidth()
		{
			if (IsSoundOffUi())
			{
				return SoundOffTextureWidth;
			}
			return IsSapphireUi() ? SapphireTextureWidth : TextureWidth;
		}

		private static float GetHudTextureHeight()
		{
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
				placementNeedsClamp = true;
				EnsureTexturesLoadedLocked();
			}
		}

		private static bool ProcessPlacementMouse()
		{
			float mouseX;
			float mouseY;
			GetMousePosition(out mouseX, out mouseY);

			bool leftDown = IsKeyHeld(Keys.LButton);
			bool rightDown = IsKeyHeld(Keys.RButton);
			bool changed = false;

			if (leftDown && !mouseDragging && !mouseScaling && IsPointInsideHud(mouseX, mouseY))
			{
				mouseDragging = true;
				lastMouseX = mouseX;
				lastMouseY = mouseY;
			}
			if (rightDown && !mouseScaling && !mouseDragging && IsPointInsideHud(mouseX, mouseY))
			{
				mouseScaling = true;
				lastMouseX = mouseX;
				lastMouseY = mouseY;
			}

			if (!leftDown)
			{
				mouseDragging = false;
			}
			if (!rightDown)
			{
				mouseScaling = false;
			}

			if (mouseDragging)
			{
				hudX = GetResolvedHudX() + mouseX - lastMouseX;
				hudY = GetResolvedHudY() + mouseY - lastMouseY;
				changed = true;
			}
			if (mouseScaling)
			{
				hudScale = Clamp(hudScale + (mouseX - lastMouseX + lastMouseY - mouseY) * 0.003f, MinHudScale, MaxHudScale);
				changed = true;
			}

			lastMouseX = mouseX;
			lastMouseY = mouseY;
			return changed;
		}

		private static bool IsPointInsideHud(float x, float y)
		{
			float left = GetResolvedHudX();
			float top = GetResolvedHudY();
			return x >= left && x <= left + GetHudTextureWidth() * hudScale && y >= top && y <= top + GetHudTextureHeight() * hudScale;
		}

		private static void GetMousePosition(out float x, out float y)
		{
			System.Drawing.Point point = Cursor.Position;
			Screen screen = Screen.PrimaryScreen;
			float screenPixelWidth = screen != null ? screen.Bounds.Width : screenWidth;
			float screenPixelHeight = screen != null ? screen.Bounds.Height : screenHeight;
			x = point.X * (screenWidth / screenPixelWidth);
			y = point.Y * (screenHeight / screenPixelHeight);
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
				SaveIniValues("Plugins\\DLS.ini", SettingsSection, new Dictionary<string, string>
				{
					{ HudXKey, GetResolvedHudX().ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudYKey, GetResolvedHudY().ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudScaleKey, hudScale.ToString(System.Globalization.CultureInfo.InvariantCulture) },
					{ HudToggleKeyKey, toggleKey.ToString() },
					{ HudToggleModifierKey, toggleModifier.ToString() },
					{ HudUiKey, selectedHudUi },
					{ HudVisibleKey, hudVisible.ToString() }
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
