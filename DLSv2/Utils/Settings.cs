using System;
using System.Collections.Generic;
using DLSv2.Threads;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000025 RID: 37
	internal class Settings
	{
		private const string IniPath = "Plugins\\DLS.ini";
		private const string SettingsSection = "Settings";
		internal const string UiSettingsSection = "UI_SETTING";

		private static readonly Dictionary<string, string[]> RequiredSettings = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
		{
			{ SettingsSection, new[] { "AudioName", "AudioRef", "DisabledControls", "ExtraPatch", "DevMode", "BrakeLights" } },
			{ UiSettingsSection, new[] { "LegacyHudEditKey", "HudX", "HudY", "HudScale", "LegacyHudX", "LegacyHudY", "LegacyHudScale", "LegacyHudUI", "LegacyHudVisible", "UiToggleKey", "UiToggleModifier" } }
		};

		private static readonly string[] RequiredInputSections =
		{
			"LOCKALL", "KILLALL", "INTLT", "INDL", "INDR", "HZRD",
			"CYCLE_STAGES", "REVERSE_CYCLE_STAGES", "TOGGLE_STAGES", "TOGGLE_STAGE3",
			"CYCLE_TA", "REVERSE_CYCLE_TA", "AUDIO_HORN", "TOGGLE_SIREN",
			"CYCLE_SIREN", "REVERSE_CYCLE_SIREN", "AUDIO_SIREN1_MANUAL",
			"AUDIO_SIREN1", "AUDIO_SIREN2", "AUDIO_SIREN3"
		};

		// Token: 0x0400009E RID: 158
		internal static InitializationFile INI = new InitializationFile(IniPath);

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000775A File Offset: 0x0000595A
		public static string AUDIONAME { get; } = Settings.INI.ReadString("Settings", "AudioName", "TOGGLE_ON");

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00007761 File Offset: 0x00005961
		public static string AUDIOREF { get; } = Settings.INI.ReadString("Settings", "AudioRef", "HUD_FRONTEND_DEFAULT_SOUNDSET");

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00007768 File Offset: 0x00005968
		public static GameControl[] DISABLEDCONTROLS { get; } = Settings.INI.ReadArray("Settings", "DisabledControls", new GameControl[] { GameControl.VehicleCinCam }, new INIExtensions.TryParseDelegate<GameControl>(Enum.TryParse<GameControl>), ',', true);

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000776F File Offset: 0x0000596F
		public static bool EXTRAPATCH { get; } = Settings.INI.ReadBoolean("Settings", "ExtraPatch", true);

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00007776 File Offset: 0x00005976
		public static bool DEVMODE { get; } = Settings.INI.ReadBoolean("Settings", "DevMode", false);

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000777D File Offset: 0x0000597D
		public static bool BRAKELIGHTS { get; } = Settings.INI.ReadBoolean("Settings", "BrakeLights", true);

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000778B File Offset: 0x0000598B
		// Token: 0x060000BF RID: 191 RVA: 0x00007784 File Offset: 0x00005984
		public Settings()
		{
			if (Settings.INI.Exists())
			{
				ValidateIni();
				foreach (string sectionName in Settings.INI.GetSectionNames())
				{
					if (!string.Equals(sectionName, SettingsSection, StringComparison.OrdinalIgnoreCase) &&
						!string.Equals(sectionName, UiSettingsSection, StringComparison.OrdinalIgnoreCase))
					{
						ControlsManager.RegisterInput(sectionName);
					}
				}
				return;
			}
			Log.WriteRph("DLS.ini was not found.", LogLevel.ERROR);
		}

		private static void ValidateIni()
		{
			Dictionary<string, HashSet<string>> entries;
			string readError;
			if (!TryReadIniEntries(IniPath, out entries, out readError))
			{
				Log.WriteRph("DLS.ini could not be validated: " + readError, LogLevel.ERROR);
				return;
			}
			List<string> missing = new List<string>();

			foreach (KeyValuePair<string, string[]> section in RequiredSettings)
			{
				HashSet<string> keys;
				if (!entries.TryGetValue(section.Key, out keys))
				{
					missing.Add("[" + section.Key + "]");
					continue;
				}
				foreach (string key in section.Value)
				{
					if (!keys.Contains(key))
					{
						missing.Add("[" + section.Key + "] " + key);
					}
				}
			}

			foreach (string section in RequiredInputSections)
			{
				if (!entries.ContainsKey(section))
				{
					missing.Add("[" + section + "]");
				}
			}

			if (missing.Count == 0)
			{
				Log.WriteRph("DLS.ini loaded correctly.");
				return;
			}

			Log.WriteRph("DLS.ini is invalid. Missing: " + string.Join(", ", missing.ToArray()) + ".", LogLevel.ERROR);
		}

		private static bool TryReadIniEntries(string path, out Dictionary<string, HashSet<string>> result, out string error)
		{
			result = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
			error = null;
			HashSet<string> currentSection = null;

			try
			{
				foreach (string line in System.IO.File.ReadAllLines(path))
				{
					string trimmed = line.Trim();
					if (trimmed.Length == 0 || trimmed.StartsWith(";", StringComparison.Ordinal) || trimmed.StartsWith("#", StringComparison.Ordinal))
					{
						continue;
					}
					if (trimmed.StartsWith("[", StringComparison.Ordinal) && trimmed.EndsWith("]", StringComparison.Ordinal))
					{
						string sectionName = trimmed.Substring(1, trimmed.Length - 2).Trim();
						if (!result.TryGetValue(sectionName, out currentSection))
						{
							currentSection = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
							result.Add(sectionName, currentSection);
						}
						continue;
					}
					int equalsIndex = trimmed.IndexOf('=');
					if (currentSection != null && equalsIndex > 0)
					{
						currentSection.Add(trimmed.Substring(0, equalsIndex).Trim());
					}
				}
			}
			catch (Exception e)
			{
				error = e.Message;
				return false;
			}

			return true;
		}
	}
}
