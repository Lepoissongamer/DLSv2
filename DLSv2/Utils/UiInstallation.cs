using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace DLSv2.Utils
{
	/// <summary>
	/// Discovers compatible UI skins and validates the files needed by their renderer.
	/// A future skin is picked up automatically when it follows a recognized
	/// legacy, Sapphire, SoundOff, or Whelen Core-S asset layout.
	/// </summary>
	internal static class UiInstallation
	{
		private const string OldDlsUi = "UI_OldDLS";
		private const string SapphireUi = "Whelen CenCom Sapphire";
		private const string SoundOffUi = "SoundOff 400 Series";
		private const string CoreSUi = "Whelen Core-S";

		private static readonly string[] BuiltInUiNames = { OldDlsUi, SapphireUi, SoundOffUi, CoreSUi };

		private static readonly string[] LegacyLayerNames =
		{
			"horn", "manual", "wail", "yelp", "ext1", "ext2", "hazard", "lind", "rind",
			"s1", "s2", "s3", "taleft", "taright", "tadiv", "tawarn", "intlt", "sb", "blkt",
			"6_l", "6_el", "6_cl", "6_cr", "6_er", "6_r"
		};

		private static readonly string[] SapphireRequiredFiles =
		{
			"box.png", "Master_Off.png", "Master_On.png",
			"button/LowPwr_Off.png", "button/Pwr_On.png",
			"button/grille_Off.png", "button/grille_on.png",
			"button/LeftAlley_off.png", "button/LeftAlley_on.png",
			"button/TakeDown_off.png", "button/TakeDown_On.png",
			"button/RightAlley_Off.png", "button/RightAlley_On.png",
			"button/mode1_Off.png", "button/Mode1_ON.png",
			"button/mode2_Off.png", "button/Mode2_On.png",
			"button/mode3_Off.png",
			"button/Select_HF.png", "button/Select_MAN.png", "button/Select_T1.png",
			"button/Select_T2.png", "button/Select_T3.png",
			"button/Left_Arrow_Off.png", "button/Left_On.png",
			"button/Right_Arrow_Off.png", "button/Right_On.png",
			"button/Flash_Arrow_Off.png", "button/Flash_On.png",
			"button/Man_Off.png", "button/Man_on.png", "button/Horn_Off.png", "button/Horn_On.png",
			"ta/off.png", "ta/ta_left.gif", "ta/ta_right.gif", "ta/ta_diverge.gif", "ta/center.gif"
		};

		private static readonly string[] SoundOffRequiredFiles =
		{
			"box.png", "Switch 1.png", "Switch 2.png", "Switch 3.png", "Switch 4.png",
			"button/Aux_Siren_Off.png", "button/Aux_Siren_On.png",
			"button/Cruise_Off.png", "button/Cruise_On.png",
			"button/Diverge_Off.png", "button/Diverge_On.png",
			"button/L_Alley_Off.png", "button/L_Alley_On.png",
			"button/Large_Button_Off.png", "button/Large_Button_On.png",
			"button/Left_Off.png", "button/Left_On.png",
			"button/R_Alley_Off.png", "button/R_Alley_On.png",
			"button/Right_Off.png", "button/Right_On.png",
			"button/TKDWN_Off.png", "button/TKDWN_On.png",
			"button/Warn_Off.png", "button/Warn_On.png",
			"ta/Diverge.gif", "ta/Left.gif", "ta/Right.gif", "ta/Warn.gif"
		};

		private static readonly string[] CoreSRequiredFiles =
		{
			"box.png", "Master_Off.png", "Master_Code1.png", "Master_Code2.png", "Master_On.png",
			"button/ARGES_On.png", "button/CRUISE_On.png", "button/DVI_On.png",
			"button/FLASH_On.png", "button/FURRY_On.png", "button/HF_On.png",
			"button/HORN_On.png", "button/LA_On.png", "button/MAN_On.png",
			"button/OFFICER_On.png", "button/PIER_On.png", "button/PINDROP_On.png",
			"button/RA_On.png", "button/RAD_On.png", "button/SCENER_On.png",
			"button/STBY_On.png", "button/TA_On.png", "button/TKDN_On.png",
			"button/VM_On.png", "button/WAIL_On.png", "button/YELP_On.png",
			"ta/DIVERGE.gif", "ta/LEFT.gif", "ta/RIGHT.gif"
		};

		internal static string[] GetAvailableUiNames()
		{
			HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string uiRoot in GetUiRootCandidates())
			{
				if (!Directory.Exists(uiRoot))
				{
					continue;
				}

				foreach (string directory in Directory.GetDirectories(uiRoot))
				{
					if (HasRecognizedLayout(directory))
					{
						names.Add(Path.GetFileName(directory));
					}
				}
			}

			if (names.Count == 0)
			{
				return (string[])BuiltInUiNames.Clone();
			}

			return names
				.OrderBy(name => Array.FindIndex(BuiltInUiNames, builtIn => string.Equals(name, builtIn, StringComparison.OrdinalIgnoreCase)) < 0 ? 1 : 0)
				.ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
				.ToArray();
		}

		internal static string FindUiDirectory(string uiName)
		{
			if (string.IsNullOrWhiteSpace(uiName))
			{
				return null;
			}

			foreach (string uiRoot in GetUiRootCandidates())
			{
				string candidate = Path.GetFullPath(Path.Combine(uiRoot, uiName));
				if (Directory.Exists(candidate) && HasRecognizedLayout(candidate))
				{
					return candidate;
				}
			}
			return null;
		}

		internal static bool IsSapphireUi(string uiName)
		{
			if (IsSoundOffUi(uiName) || IsCoreSUi(uiName))
			{
				return false;
			}
			string directory = FindUiDirectory(uiName);
			if (directory != null)
			{
				return File.Exists(Path.Combine(directory, "box.png"));
			}
			return string.Equals(uiName, SapphireUi, StringComparison.OrdinalIgnoreCase);
		}

		internal static bool IsSoundOffUi(string uiName)
		{
			string directory = FindUiDirectory(uiName);
			if (directory != null)
			{
				return File.Exists(Path.Combine(directory, "box.png")) &&
					File.Exists(Path.Combine(directory, "button", "Large_Button_Off.png")) &&
					File.Exists(Path.Combine(directory, "button", "Large_Button_On.png"));
			}
			return string.Equals(uiName, SoundOffUi, StringComparison.OrdinalIgnoreCase);
		}

		internal static bool IsCoreSUi(string uiName)
		{
			string directory = FindUiDirectory(uiName);
			if (directory != null)
			{
				return File.Exists(Path.Combine(directory, "box.png")) &&
					File.Exists(Path.Combine(directory, "Master_Off.png")) &&
					File.Exists(Path.Combine(directory, "Master_On.png")) &&
					File.Exists(Path.Combine(directory, "button", "STBY_On.png")) &&
					File.Exists(Path.Combine(directory, "button", "ARGES_On.png")) &&
					File.Exists(Path.Combine(directory, "button", "DVI_On.png")) &&
					File.Exists(Path.Combine(directory, "button", "FURRY_On.png"));
			}
			return string.Equals(uiName, CoreSUi, StringComparison.OrdinalIgnoreCase);
		}

		internal static void ValidateUiFiles()
		{
			try
			{
				List<string> missing = new List<string>();
				HashSet<string> checkedUis = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

				foreach (string builtInUi in BuiltInUiNames)
				{
					ValidateUi(builtInUi, missing);
					checkedUis.Add(builtInUi);
				}

				foreach (string uiName in GetAvailableUiNames())
				{
					if (checkedUis.Add(uiName))
					{
						ValidateUi(uiName, missing);
					}
				}

				if (missing.Count == 0)
				{
					Log.WriteRph("All UI files loaded correctly.");
					return;
				}

				Log.WriteRph("UI file validation failed. Missing: " + string.Join(", ", missing.ToArray()) + ".", LogLevel.ERROR);
			}
			catch (Exception e)
			{
				Log.WriteRph("UI file validation failed: " + e.Message, LogLevel.ERROR);
			}
		}

		internal static void ValidateRageNativeUi()
		{
			try
			{
				string assemblyPath = FindRageNativeUi();
				if (assemblyPath == null)
				{
					Log.WriteRph("RAGENativeUI was not found. PLS install the lastest version of RNUI", LogLevel.ERROR);
					return;
				}

				AssemblyName assemblyName = AssemblyName.GetAssemblyName(assemblyPath);
				if (!string.Equals(assemblyName.Name, "RAGENativeUI", StringComparison.OrdinalIgnoreCase))
				{
					Log.WriteRph("RAGENativeUI was not found. The detected DLL is invalid.", LogLevel.ERROR);
					return;
				}

				string version = FileVersionInfo.GetVersionInfo(assemblyPath).FileVersion;
				Log.WriteRph("RAGENativeUI detected" + (string.IsNullOrWhiteSpace(version) ? "." : " (version " + version + ")."));
			}
			catch (Exception e)
			{
				Log.WriteRph("RAGENativeUI could not be validated: " + e.Message, LogLevel.ERROR);
			}
		}

		private static void ValidateUi(string uiName, List<string> missing)
		{
			string directory = FindUiDirectory(uiName);
			if (directory == null)
			{
				missing.Add("UI/" + uiName);
				return;
			}

			if (IsSoundOffUi(uiName))
			{
				foreach (string relativePath in SoundOffRequiredFiles)
				{
					AddIfMissing(directory, uiName, relativePath, missing);
				}
				return;
			}

			if (IsCoreSUi(uiName))
			{
				foreach (string relativePath in CoreSRequiredFiles)
				{
					AddIfMissing(directory, uiName, relativePath, missing);
				}
				return;
			}

			if (File.Exists(Path.Combine(directory, "box.png")))
			{
				foreach (string relativePath in SapphireRequiredFiles)
				{
					AddIfMissing(directory, uiName, relativePath, missing);
				}

				if (!File.Exists(Path.Combine(directory, "button", "Mode3_On.png")) &&
					!File.Exists(Path.Combine(directory, "button", "Modfe3_On.png")))
				{
					missing.Add("UI/" + uiName + "/button/Mode3_On.png (or Modfe3_On.png)");
				}
				return;
			}

			AddIfMissing(directory, uiName, "background.png", missing);
			foreach (string layer in LegacyLayerNames)
			{
				AddIfMissing(directory, uiName, layer + "_on.png", missing);
				AddIfMissing(directory, uiName, layer + "_off.png", missing);
			}
		}

		private static void AddIfMissing(string directory, string uiName, string relativePath, List<string> missing)
		{
			string localPath = relativePath.Replace('/', Path.DirectorySeparatorChar);
			if (!File.Exists(Path.Combine(directory, localPath)))
			{
				missing.Add("UI/" + uiName + "/" + relativePath);
			}
		}

		private static bool HasRecognizedLayout(string directory)
		{
			return File.Exists(Path.Combine(directory, "background.png")) ||
				File.Exists(Path.Combine(directory, "box.png")) ||
				File.Exists(Path.Combine(directory, "base.png"));
		}

		private static IEnumerable<string> GetUiRootCandidates()
		{
			string dllDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string currentDirectory = Environment.CurrentDirectory;
			string[] candidates =
			{
				Path.Combine(dllDirectory, "UI"),
				Path.Combine(dllDirectory, "DLS", "UI"),
				Path.Combine(dllDirectory, "..", "UI"),
				Path.Combine(currentDirectory, "Plugins", "DLS", "UI"),
				Path.Combine(currentDirectory, "DLS", "UI")
			};

			return candidates.Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase);
		}

		private static string FindRageNativeUi()
		{
			Assembly loadedAssembly = AppDomain.CurrentDomain.GetAssemblies()
				.FirstOrDefault(assembly => string.Equals(assembly.GetName().Name, "RAGENativeUI", StringComparison.OrdinalIgnoreCase));
			if (loadedAssembly != null && !string.IsNullOrWhiteSpace(loadedAssembly.Location) && File.Exists(loadedAssembly.Location))
			{
				return loadedAssembly.Location;
			}

			string dllDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string currentDirectory = Environment.CurrentDirectory;
			string[] candidates =
			{
				Path.Combine(dllDirectory, "RAGENativeUI.dll"),
				Path.Combine(dllDirectory, "..", "RAGENativeUI.dll"),
				Path.Combine(currentDirectory, "RAGENativeUI.dll"),
				Path.Combine(currentDirectory, "Plugins", "RAGENativeUI.dll")
			};

			return candidates.Select(Path.GetFullPath).FirstOrDefault(File.Exists);
		}
	}
}
