using System;
using System.Collections.Generic;
using System.IO;
using DLSv2.Utils;
using Rage;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private static readonly string[] SapphireDynamicTextureNames =
		{
			"box", "Master_Off", "Master_1", "Master_2", "Master_3",
			"button/AH_On", "button/AUX1_On", "button/AUX2_On", "button/FLASH_On",
			"button/GUNLCK_On", "button/LA_On", "button/LOWPWR_On", "button/LTA_On",
			"button/MAN_On", "button/OVRRDE_On", "button/RA_On", "button/RTA_On", "button/TKDN_On",
			"siren dial/HF_On", "siren dial/MAN_On", "siren dial/PA_On", "siren dial/RAD_On",
			"siren dial/T1_On", "siren dial/T2_On", "siren dial/T3_On"
		};
		private static readonly string[] SapphireAnimatedTextureNames =
		{
			"ta/LEFT", "ta/RIGHT", "ta/DIVERGE"
		};
		private static readonly string[] SmartControllerTextureNames =
		{
			"box", "Switch 1", "Switch 2", "Switch 3", "Switch 4",
			"button/AH", "button/DIM", "button/FLOOD", "button/GUNLOCK", "button/LA",
			"button/LRCO", "button/MAN", "button/PA", "button/RA", "button/RADIO",
			"button/RMBLR", "button/STBY", "button/TKDN", "button/TRUNK", "button/WAIL",
			"button/WARN", "button/YELP"
		};
		private static readonly string[] SmartControllerAnimatedTextureNames =
		{
			"ta/DIV", "ta/LEFT", "ta/RIGHT", "ta/WARN_v1", "ta/WARN_v2"
		};
		private static readonly string[] SoundOffTextureNames =
		{
			"box",
			"Switch 1",
			"Switch 2",
			"Switch 3",
			"Switch 4",
			"button/Aux_Siren_Off",
			"button/Aux_Siren_On",
			"button/Cruise_Off",
			"button/Cruise_On",
			"button/Diverge_Off",
			"button/Diverge_On",
			"button/L_Alley_Off",
			"button/L_Alley_On",
			"button/Large_Button_Off",
			"button/Large_Button_On",
			"button/Left_Off",
			"button/Left_On",
			"button/R_Alley_Off",
			"button/R_Alley_On",
			"button/Right_Off",
			"button/Right_On",
			"button/TKDWN_Off",
			"button/TKDWN_On",
			"button/Warn_Off",
			"button/Warn_On"
		};
		private static readonly string[] SoundOffAnimatedTextureNames =
		{
			"ta/Left",
			"ta/Right",
			"ta/Diverge",
			"ta/Warn"
		};
		private static readonly string[] CoreSTextureNames =
		{
			"box",
			"Master_Off",
			"Master_Code1",
			"Master_Code2",
			"Master_On",
			"button/ARGES_On",
			"button/CRUISE_On",
			"button/DVI_On",
			"button/FLASH_On",
			"button/FURRY_On",
			"button/HF_On",
			"button/HORN_On",
			"button/LA_On",
			"button/MAN_On",
			"button/OFFICER_On",
			"button/PIER_On",
			"button/PINDROP_On",
			"button/RAD_On",
			"button/RA_On",
			"button/SCENER_On",
			"button/STBY_On",
			"button/TA_On",
			"button/TKDN_On",
			"button/VM_On",
			"button/WAIL_On",
			"button/YELP_On"
		};
		private static readonly string[] CoreSAnimatedTextureNames =
		{
			"ta/LEFT",
			"ta/RIGHT",
			"ta/DIVERGE"
		};

		private static void EnsureTexturesLoaded()
		{
			lock (SyncRoot)
			{
				EnsureTexturesLoadedLocked();
			}
		}

		private static void EnsureTexturesLoadedLocked()
		{
			if (texturesLoaded || texturesFailed)
			{
				return;
			}

			HudTextureCache cachedTextures;
			if (textureCaches.TryGetValue(selectedHudUi, out cachedTextures))
			{
				textures = cachedTextures.Textures;
				animatedTextures = cachedTextures.AnimatedTextures;
				sapphireTextureSet = cachedTextures.SapphireTextures;
				soundOffTextureSet = cachedTextures.SoundOffTextures;
				coreSTextureSet = cachedTextures.CoreSTextures;
				smartControllerTextureSet = cachedTextures.SmartControllerTextures;
				texturesLoaded = true;
				return;
			}

			textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
			animatedTextures = new Dictionary<string, HudAnimation>(StringComparer.OrdinalIgnoreCase);
			sapphireTextureSet = null;
			soundOffTextureSet = null;
			coreSTextureSet = null;
			smartControllerTextureSet = null;
			string root = FindTextureRoot();
			if (root == null)
			{
				"DLS legacy HUD texture folder not found. Expected plugins\\DLS\\UI | PLS re install them from the installation folder.".ToLog(LogLevel.ERROR);
				texturesFailed = true;
				return;
			}

			try
			{
				if (IsSmartControllerUi())
				{
					LoadSmartControllerTextures(root);
					texturesLoaded = smartControllerTextureSet != null && smartControllerTextureSet.Base != null;
				}
				else if (IsCoreSUi())
				{
					LoadCoreSTextures(root);
					texturesLoaded = coreSTextureSet != null && coreSTextureSet.Base != null;
				}
				else if (IsSoundOffUi())
				{
					LoadSoundOffTextures(root);
					texturesLoaded = soundOffTextureSet != null && soundOffTextureSet.Base != null;
				}
				else if (IsSapphireUi())
				{
					LoadSapphireTextures(root);
					texturesLoaded = sapphireTextureSet != null && sapphireTextureSet.Base != null;
				}
				else
				{
					foreach (string name in LayerNames)
					{
						if (name == "background" || name.EndsWith("_off", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						string path = Path.Combine(root, name + ".png");
						if (File.Exists(path))
						{
							textures[name] = Game.CreateTextureFromFile(path);
						}
					}
					CreateOldDlsBaseTexture(root);
					texturesLoaded = textures.ContainsKey(OldDlsBaseKey);
				}
				texturesFailed = !texturesLoaded;
				if (texturesLoaded)
				{
					textureCaches[selectedHudUi] = new HudTextureCache(textures, animatedTextures, sapphireTextureSet, soundOffTextureSet, coreSTextureSet, smartControllerTextureSet);
				}
				("Loaded DLS legacy HUD textures from " + root).ToLog(texturesLoaded ? LogLevel.INFO : LogLevel.ERROR);
			}
			catch (Exception e)
			{
				("Failed to load DLS 1.0.4 HUD textures: " + e.Message).ToLog(LogLevel.ERROR);
				texturesFailed = true;
			}
		}

		private static void CreateOldDlsBaseTexture(string root)
		{
			string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_OldDls_Base");
			Directory.CreateDirectory(cacheDirectory);
			string outputPath = Path.Combine(cacheDirectory, "base.png");

			using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap((int)TextureWidth, (int)TextureHeight))
			using (System.Drawing.Graphics drawing = System.Drawing.Graphics.FromImage(bitmap))
			{
				drawing.Clear(System.Drawing.Color.Transparent);
				DrawSapphireBaseImage(drawing, root, "background.png", 0f, 0f, TextureWidth, TextureHeight);
				foreach (string layer in OldDlsOffLayers)
				{
					DrawSapphireBaseImage(drawing, root, layer + ".png", 0f, 0f, TextureWidth, TextureHeight);
				}
				bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
			}

			textures[OldDlsBaseKey] = Game.CreateTextureFromFile(outputPath);
		}

		private static void LoadSapphireTextures(string root)
		{
			foreach (string name in SapphireDynamicTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".png");
				if (File.Exists(path))
				{
					textures[name] = Game.CreateTextureFromFile(path);
				}
			}

			foreach (string name in SapphireAnimatedTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".gif");
				if (File.Exists(path))
				{
					LoadAnimatedGifTexture(name, path);
				}
			}

			sapphireTextureSet = CreateSapphireTextureSet();
		}

		private static void LoadSmartControllerTextures(string root)
		{
			foreach (string name in SmartControllerTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".png");
				if (File.Exists(path))
				{
					textures[name] = Game.CreateTextureFromFile(path);
				}
			}

			foreach (string name in SmartControllerAnimatedTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".gif");
				if (File.Exists(path))
				{
					LoadAnimatedGifTexture(name, path);
				}
			}

			smartControllerTextureSet = CreateSmartControllerTextureSet();
		}

		private static void LoadSoundOffTextures(string root)
		{
			foreach (string name in SoundOffTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".png");
				if (File.Exists(path))
				{
					textures[name] = Game.CreateTextureFromFile(path);
				}
			}

			foreach (string name in SoundOffAnimatedTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".gif");
				if (File.Exists(path))
				{
					LoadAnimatedGifTexture(name, path);
				}
			}

			string indicatorTexturePath = CreateSoundOffIndicatorTexture(root);
			textures["__soundoff_indicator_on"] = Game.CreateTextureFromFile(indicatorTexturePath);

			soundOffTextureSet = CreateSoundOffTextureSet();
		}

		private static void LoadCoreSTextures(string root)
		{
			foreach (string name in CoreSTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".png");
				if (File.Exists(path))
				{
					textures[name] = Game.CreateTextureFromFile(path);
				}
			}

			foreach (string name in CoreSAnimatedTextureNames)
			{
				string path = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar) + ".gif");
				if (File.Exists(path))
				{
					LoadAnimatedGifTexture(name, path);
				}
			}

			coreSTextureSet = CreateCoreSTextureSet();
		}

		private static string CreateSoundOffIndicatorTexture(string root)
		{
			string auxSirenPath = Path.Combine(root, "button", "Aux_Siren_On.png");
			FileInfo sourceFile = new FileInfo(auxSirenPath);
			string version = sourceFile.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) +
				"_" + sourceFile.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
			string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_SoundOff_Assets");
			Directory.CreateDirectory(cacheDirectory);
			string outputPath = Path.Combine(cacheDirectory, "aux_indicator_" + version + ".png");
			if (File.Exists(outputPath))
			{
				return outputPath;
			}

			System.Drawing.Color fillColor;
			System.Drawing.Color borderColor;
			using (System.Drawing.Bitmap auxSiren = new System.Drawing.Bitmap(auxSirenPath))
			{
				fillColor = auxSiren.GetPixel(auxSiren.Width / 2, auxSiren.Height / 2);
				borderColor = auxSiren.GetPixel(Math.Min(5, auxSiren.Width - 1), auxSiren.Height / 2);
			}

			using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(39, 39))
			using (System.Drawing.Graphics drawing = System.Drawing.Graphics.FromImage(bitmap))
			using (System.Drawing.Brush fill = new System.Drawing.SolidBrush(fillColor))
			using (System.Drawing.Pen border = new System.Drawing.Pen(borderColor, 2f))
			{
				drawing.Clear(System.Drawing.Color.Transparent);
				drawing.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
				drawing.FillEllipse(fill, 2f, 2f, 34f, 34f);
				drawing.DrawEllipse(border, 2f, 2f, 34f, 34f);
				bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
			}

			return outputPath;
		}

		private static void DrawSapphireBaseImage(System.Drawing.Graphics drawing, string root, string relativePath, float x, float y, float width, float height)
		{
			string path = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
			if (!File.Exists(path))
			{
				return;
			}
			using (System.Drawing.Image image = System.Drawing.Image.FromFile(path))
			{
				drawing.DrawImage(image, x, y, width, height);
			}
		}

		private static SapphireTextureSet CreateSapphireTextureSet()
		{
			return new SapphireTextureSet
			{
				Base = GetTextureReference("box"),
				MasterOff = GetTextureReference("Master_Off"),
				Master1 = GetTextureReference("Master_1"),
				Master2 = GetTextureReference("Master_2"),
				Master3 = GetTextureReference("Master_3"),
				LeftAlleyOn = GetTextureReference("button/LA_On"),
				TakedownOn = GetTextureReference("button/TKDN_On"),
				RightAlleyOn = GetTextureReference("button/RA_On"),
				OverrideOn = GetTextureReference("button/OVRRDE_On"),
				Aux1On = GetTextureReference("button/AUX1_On"),
				Aux2On = GetTextureReference("button/AUX2_On"),
				LowPowerOn = GetTextureReference("button/LOWPWR_On"),
				GunLockOn = GetTextureReference("button/GUNLCK_On"),
				DialRadio = GetTextureReference("siren dial/RAD_On"),
				DialPa = GetTextureReference("siren dial/PA_On"),
				DialManual = GetTextureReference("siren dial/MAN_On"),
				DialHandsFree = GetTextureReference("siren dial/HF_On"),
				DialT1 = GetTextureReference("siren dial/T1_On"),
				DialT2 = GetTextureReference("siren dial/T2_On"),
				DialT3 = GetTextureReference("siren dial/T3_On"),
				TaLeft = GetAnimatedTextureReference("ta/LEFT"),
				TaRight = GetAnimatedTextureReference("ta/RIGHT"),
				TaSplit = GetAnimatedTextureReference("ta/DIVERGE"),
				TaLeftOn = GetTextureReference("button/LTA_On"),
				TaRightOn = GetTextureReference("button/RTA_On"),
				TaFlashOn = GetTextureReference("button/FLASH_On"),
				ManualOn = GetTextureReference("button/MAN_On"),
				HornOn = GetTextureReference("button/AH_On")
			};
		}

		private static SmartControllerTextureSet CreateSmartControllerTextureSet()
		{
			return new SmartControllerTextureSet
			{
				Base = GetTextureReference("box"),
				SwitchOff = GetTextureReference("Switch 1"),
				SwitchStage1 = GetTextureReference("Switch 2"),
				SwitchStage2 = GetTextureReference("Switch 3"),
				SwitchStage3 = GetTextureReference("Switch 4"),
				LrcoOn = GetTextureReference("button/LRCO"),
				WarnOn = GetTextureReference("button/WARN"),
				DimOn = GetTextureReference("button/DIM"),
				FloodOn = GetTextureReference("button/FLOOD"),
				StandbyOn = GetTextureReference("button/STBY"),
				RadioOn = GetTextureReference("button/RADIO"),
				PaOn = GetTextureReference("button/PA"),
				WailOn = GetTextureReference("button/WAIL"),
				YelpOn = GetTextureReference("button/YELP"),
				ManualOn = GetTextureReference("button/MAN"),
				HornOn = GetTextureReference("button/AH"),
				RumblerOn = GetTextureReference("button/RMBLR"),
				LeftAlleyOn = GetTextureReference("button/LA"),
				TakedownOn = GetTextureReference("button/TKDN"),
				RightAlleyOn = GetTextureReference("button/RA"),
				TrunkOn = GetTextureReference("button/TRUNK"),
				GunLockOn = GetTextureReference("button/GUNLOCK"),
				TaLeft = GetAnimatedTextureReference("ta/LEFT"),
				TaRight = GetAnimatedTextureReference("ta/RIGHT"),
				TaSplit = GetAnimatedTextureReference("ta/DIV"),
				TaWarn = GetAnimatedTextureReference("ta/WARN_v1") ?? GetAnimatedTextureReference("ta/WARN_v2")
			};
		}

		private static SoundOffTextureSet CreateSoundOffTextureSet()
		{
			return new SoundOffTextureSet
			{
				Base = GetTextureReference("box"),
				IndicatorOn = GetTextureReference("__soundoff_indicator_on"),
				LargeButtonOff = GetTextureReference("button/Large_Button_Off"),
				LargeButtonOn = GetTextureReference("button/Large_Button_On"),
				AuxSirenOff = GetTextureReference("button/Aux_Siren_Off"),
				AuxSirenOn = GetTextureReference("button/Aux_Siren_On"),
				CruiseOff = GetTextureReference("button/Cruise_Off"),
				CruiseOn = GetTextureReference("button/Cruise_On"),
				TakedownOff = GetTextureReference("button/TKDWN_Off"),
				TakedownOn = GetTextureReference("button/TKDWN_On"),
				LeftAlleyOff = GetTextureReference("button/L_Alley_Off"),
				LeftAlleyOn = GetTextureReference("button/L_Alley_On"),
				RightAlleyOff = GetTextureReference("button/R_Alley_Off"),
				RightAlleyOn = GetTextureReference("button/R_Alley_On"),
				TaLeftOff = GetTextureReference("button/Left_Off"),
				TaLeftOn = GetTextureReference("button/Left_On"),
				TaSplitOff = GetTextureReference("button/Diverge_Off"),
				TaSplitOn = GetTextureReference("button/Diverge_On"),
				TaRightOff = GetTextureReference("button/Right_Off"),
				TaRightOn = GetTextureReference("button/Right_On"),
				TaWarnOff = GetTextureReference("button/Warn_Off"),
				TaWarnOn = GetTextureReference("button/Warn_On"),
				SwitchOff = GetTextureReference("Switch 1"),
				SwitchStage1 = GetTextureReference("Switch 2"),
				SwitchStage2 = GetTextureReference("Switch 3"),
				SwitchStage3 = GetTextureReference("Switch 4"),
				TaLeft = GetAnimatedTextureReference("ta/Left"),
				TaRight = GetAnimatedTextureReference("ta/Right"),
				TaSplit = GetAnimatedTextureReference("ta/Diverge"),
				TaWarn = GetAnimatedTextureReference("ta/Warn")
			};
		}

		private static CoreSTextureSet CreateCoreSTextureSet()
		{
			return new CoreSTextureSet
			{
				Base = GetTextureReference("box"),
				MasterOff = GetTextureReference("Master_Off"),
				MasterCode1 = GetTextureReference("Master_Code1"),
				MasterCode2 = GetTextureReference("Master_Code2"),
				MasterOn = GetTextureReference("Master_On"),
				StandbyOn = GetTextureReference("button/STBY_On"),
				RadioOn = GetTextureReference("button/RAD_On"),
				HandsFreeOn = GetTextureReference("button/HF_On"),
				WailOn = GetTextureReference("button/WAIL_On"),
				YelpOn = GetTextureReference("button/YELP_On"),
				PiercerOn = GetTextureReference("button/PIER_On"),
				ManualOn = GetTextureReference("button/MAN_On"),
				HornOn = GetTextureReference("button/HORN_On"),
				LeftAlleyOn = GetTextureReference("button/LA_On"),
				TakedownOn = GetTextureReference("button/TKDN_On"),
				SceneRearOn = GetTextureReference("button/SCENER_On"),
				RightAlleyOn = GetTextureReference("button/RA_On"),
				FurryOn = GetTextureReference("button/FURRY_On"),
				OfficerDownOn = GetTextureReference("button/OFFICER_On"),
				VoiceMessageOn = GetTextureReference("button/VM_On"),
				ArgesOn = GetTextureReference("button/ARGES_On"),
				PinDropOn = GetTextureReference("button/PINDROP_On"),
				CruiseOn = GetTextureReference("button/CRUISE_On"),
				TrafficAdvisorOn = GetTextureReference("button/TA_On"),
				FlashOn = GetTextureReference("button/FLASH_On"),
				DviOn = GetTextureReference("button/DVI_On"),
				TaLeft = GetAnimatedTextureReference("ta/LEFT"),
				TaRight = GetAnimatedTextureReference("ta/RIGHT"),
				TaSplit = GetAnimatedTextureReference("ta/DIVERGE")
			};
		}

		private static Texture GetTextureReference(string name)
		{
			Texture texture;
			return textures.TryGetValue(name, out texture) ? texture : null;
		}

		private static HudAnimation GetAnimatedTextureReference(string name)
		{
			HudAnimation animation;
			return animatedTextures.TryGetValue(name, out animation) ? animation : null;
		}

		private static void LoadAnimatedGifTexture(string key, string path)
		{
			List<Texture> frames = new List<Texture>();
			int[] frameDurations;
			using (System.Drawing.Image image = System.Drawing.Image.FromFile(path))
			{
				System.Drawing.Imaging.FrameDimension dimension = new System.Drawing.Imaging.FrameDimension(image.FrameDimensionsList[0]);
				int frameCount = image.GetFrameCount(dimension);
				frameDurations = GetGifFrameDurations(image, frameCount);
				FileInfo sourceFile = new FileInfo(path);
				string cacheVersion = sourceFile.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) + "_" + sourceFile.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
				string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_Hud_GifFrames", SanitizeFileName(selectedHudUi), SanitizeFileName(key), cacheVersion);
				Directory.CreateDirectory(cacheDirectory);

				string[] cachedFrames = Directory.GetFiles(cacheDirectory, "frame_*.png");
				if (cachedFrames.Length == frameCount)
				{
					Array.Sort(cachedFrames, StringComparer.OrdinalIgnoreCase);
					foreach (string framePath in cachedFrames)
					{
						frames.Add(Game.CreateTextureFromFile(framePath));
					}
					animatedTextures[key] = new HudAnimation(frames, frameDurations);
					return;
				}

				for (int i = 0; i < frameCount; i++)
				{
					image.SelectActiveFrame(dimension, i);
					string framePath = Path.Combine(cacheDirectory, "frame_" + i.ToString("00", System.Globalization.CultureInfo.InvariantCulture) + ".png");
					using (System.Drawing.Bitmap frame = new System.Drawing.Bitmap(image.Width, image.Height))
					using (System.Drawing.Graphics frameGraphics = System.Drawing.Graphics.FromImage(frame))
					{
						frameGraphics.Clear(System.Drawing.Color.Transparent);
						frameGraphics.DrawImage(image, 0, 0, image.Width, image.Height);
						frame.Save(framePath, System.Drawing.Imaging.ImageFormat.Png);
					}
					frames.Add(Game.CreateTextureFromFile(framePath));
				}
			}

			animatedTextures[key] = new HudAnimation(frames, frameDurations);
		}

		private static int[] GetGifFrameDurations(System.Drawing.Image image, int frameCount)
		{
			const int DefaultDuration = 120;
			int[] durations = new int[frameCount];
			for (int i = 0; i < durations.Length; i++)
			{
				durations[i] = DefaultDuration;
			}

			try
			{
				byte[] delayData = image.GetPropertyItem(0x5100).Value;
				for (int i = 0; i < frameCount && (i + 1) * sizeof(int) <= delayData.Length; i++)
				{
					int duration = BitConverter.ToInt32(delayData, i * sizeof(int)) * 10;
					if (duration > 0)
					{
						durations[i] = duration;
					}
				}
			}
			catch (Exception)
			{
			}

			return durations;
		}

		private static string SanitizeFileName(string value)
		{
			foreach (char c in Path.GetInvalidFileNameChars())
			{
				value = value.Replace(c, '_');
			}
			return value.Replace('/', '_').Replace('\\', '_');
		}

		private static string FindTextureRoot()
		{
			return UiInstallation.FindUiDirectory(selectedHudUi);
		}
	}
}
