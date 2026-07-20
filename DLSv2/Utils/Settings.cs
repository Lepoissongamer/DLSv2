using System;
using DLSv2.Threads;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000025 RID: 37
	internal class Settings
	{
		// Token: 0x0400009E RID: 158
		internal static InitializationFile INI = new InitializationFile("Plugins\\DLS.ini");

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
		public static bool HUDENABLED { get; } = Settings.INI.ReadBoolean("Settings", "HudEnabled", true);

		// Token: 0x060000BF RID: 191 RVA: 0x00007784 File Offset: 0x00005984
		public Settings()
		{
			if (Settings.INI.Exists())
			{
				"Loaded: DLS.ini".ToLog(LogLevel.INFO);
				foreach (string sectionName in Settings.INI.GetSectionNames())
				{
					if (!(sectionName == "Settings"))
					{
						ControlsManager.RegisterInput(sectionName);
					}
				}
				return;
			}
			"DLS.ini was not found!".ToLog(LogLevel.ERROR);
		}
	}
}
