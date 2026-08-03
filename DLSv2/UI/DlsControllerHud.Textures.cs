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
			"Master_On",
			"button/Pwr_On",
			"button/grille_on",
			"button/LeftAlley_on",
			"button/TakeDown_On",
			"button/RightAlley_On",
			"button/Mode1_ON",
			"button/Mode2_On",
			"button/Mode3_On",
			"button/Modfe3_On",
			"button/Select_HF",
			"button/Select_MAN",
			"button/Select_T1",
			"button/Select_T2",
			"button/Select_T3",
			"button/Left_On",
			"button/Right_On",
			"button/Flash_On",
			"button/Man_on",
			"button/Horn_On"
		};
		private static readonly string[] SapphireAnimatedTextureNames =
		{
			"ta/ta_left",
			"ta/ta_right",
			"ta/ta_diverge",
			"ta/center"
		};
		private static readonly string[] SoundOffTextureNames =
		{
			"base",
			"Switch 2",
			"Switch 3",
			"Switch 4",
			"button/Aux_Siren_On",
			"button/Cruise_On",
			"button/Diverge_On",
			"button/L_Alley_On",
			"button/Large_Button_On",
			"button/Left_On",
			"button/R_Alley_On",
			"button/Right_On",
			"button/TKDWN_On",
			"button/Warn_On"
		};
		private static readonly string[] SoundOffAnimatedTextureNames =
		{
			"ta/Left",
			"ta/Right",
			"ta/Diverge",
			"ta/Warn"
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
				texturesLoaded = true;
				return;
			}

			textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
			animatedTextures = new Dictionary<string, List<Texture>>(StringComparer.OrdinalIgnoreCase);
			sapphireTextureSet = null;
			soundOffTextureSet = null;
			string root = FindTextureRoot();
			if (root == null)
			{
				"DLS legacy HUD texture folder not found. Expected plugins\\DLS\\UI | PLS re install them from the installation folder.".ToLog(LogLevel.ERROR);
				texturesFailed = true;
				return;
			}

			try
			{
				if (IsSoundOffUi())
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
					textureCaches[selectedHudUi] = new HudTextureCache(textures, animatedTextures, sapphireTextureSet, soundOffTextureSet);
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

			string basePath = CreateSapphireBaseTexture(root);
			textures["__sapphire_base"] = Game.CreateTextureFromFile(basePath);
			sapphireTextureSet = CreateSapphireTextureSet();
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

			soundOffTextureSet = CreateSoundOffTextureSet();
		}

		private static string CreateSapphireBaseTexture(string root)
		{
			string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_Sapphire_Base");
			Directory.CreateDirectory(cacheDirectory);
			string outputPath = Path.Combine(cacheDirectory, "base.png");

			using (System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap((int)SapphireTextureWidth, (int)SapphireTextureHeight))
			using (System.Drawing.Graphics drawing = System.Drawing.Graphics.FromImage(bitmap))
			{
				drawing.Clear(System.Drawing.Color.Transparent);
				DrawSapphireBaseImage(drawing, root, "box.png", 0f, 0f, SapphireTextureWidth, SapphireTextureHeight);
				DrawSapphireBaseImage(drawing, root, "Master_Off.png", 64f, 220f, 297f, 242f);
				DrawSapphireBaseImage(drawing, root, "button/LowPwr_Off.png", 88f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/grille_Off.png", 214f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/LeftAlley_off.png", 340f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/TakeDown_off.png", 466f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/RightAlley_Off.png", 592f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/mode1_Off.png", 718f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/mode2_Off.png", 844f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/mode3_Off.png", 970f, 91f, 116f, 88f);
				DrawSapphireBaseImage(drawing, root, "ta/off.png", 76f, 494f, 401f, 88f);
				DrawSapphireBaseImage(drawing, root, "button/Left_Arrow_Off.png", 502f, 496f, 165f, 86f);
				DrawSapphireBaseImage(drawing, root, "button/Right_Arrow_Off.png", 704f, 496f, 165f, 86f);
				DrawSapphireBaseImage(drawing, root, "button/Flash_Arrow_Off.png", 906f, 496f, 165f, 86f);
				DrawSapphireBaseImage(drawing, root, "button/Man_Off.png", 742f, 224f, 222f, 105f);
				DrawSapphireBaseImage(drawing, root, "button/Horn_Off.png", 742f, 337f, 222f, 105f);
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
				Base = GetTextureReference("__sapphire_base"),
				MasterOn = GetTextureReference("Master_On"),
				PowerOn = GetTextureReference("button/Pwr_On"),
				GrilleOn = GetTextureReference("button/grille_on"),
				LeftAlleyOn = GetTextureReference("button/LeftAlley_on"),
				TakedownOn = GetTextureReference("button/TakeDown_On"),
				RightAlleyOn = GetTextureReference("button/RightAlley_On"),
				Mode1On = GetTextureReference("button/Mode1_ON"),
				Mode2On = GetTextureReference("button/Mode2_On"),
				Mode3On = GetTextureReference("button/Mode3_On") ?? GetTextureReference("button/Modfe3_On"),
				SelectHf = GetTextureReference("button/Select_HF"),
				SelectManual = GetTextureReference("button/Select_MAN"),
				SelectT1 = GetTextureReference("button/Select_T1"),
				SelectT2 = GetTextureReference("button/Select_T2"),
				SelectT3 = GetTextureReference("button/Select_T3"),
				TaLeft = GetAnimatedTextureReference("ta/ta_left"),
				TaRight = GetAnimatedTextureReference("ta/ta_right"),
				TaSplit = GetAnimatedTextureReference("ta/ta_diverge"),
				TaWarn = GetAnimatedTextureReference("ta/center"),
				TaLeftOn = GetTextureReference("button/Left_On"),
				TaRightOn = GetTextureReference("button/Right_On"),
				TaFlashOn = GetTextureReference("button/Flash_On"),
				ManualOn = GetTextureReference("button/Man_on"),
				HornOn = GetTextureReference("button/Horn_On")
			};
		}

		private static SoundOffTextureSet CreateSoundOffTextureSet()
		{
			return new SoundOffTextureSet
			{
				Base = GetTextureReference("base"),
				LargeButtonOn = GetTextureReference("button/Large_Button_On"),
				AuxSirenOn = GetTextureReference("button/Aux_Siren_On"),
				CruiseOn = GetTextureReference("button/Cruise_On"),
				TakedownOn = GetTextureReference("button/TKDWN_On"),
				LeftAlleyOn = GetTextureReference("button/L_Alley_On"),
				RightAlleyOn = GetTextureReference("button/R_Alley_On"),
				TaLeftOn = GetTextureReference("button/Left_On"),
				TaSplitOn = GetTextureReference("button/Diverge_On"),
				TaRightOn = GetTextureReference("button/Right_On"),
				TaWarnOn = GetTextureReference("button/Warn_On"),
				SwitchStage1 = GetTextureReference("Switch 2"),
				SwitchStage2 = GetTextureReference("Switch 3"),
				SwitchStage3 = GetTextureReference("Switch 4"),
				TaLeft = GetAnimatedTextureReference("ta/Left"),
				TaRight = GetAnimatedTextureReference("ta/Right"),
				TaSplit = GetAnimatedTextureReference("ta/Diverge"),
				TaWarn = GetAnimatedTextureReference("ta/Warn")
			};
		}

		private static Texture GetTextureReference(string name)
		{
			Texture texture;
			return textures.TryGetValue(name, out texture) ? texture : null;
		}

		private static List<Texture> GetAnimatedTextureReference(string name)
		{
			List<Texture> frames;
			return animatedTextures.TryGetValue(name, out frames) ? frames : null;
		}

		private static void LoadAnimatedGifTexture(string key, string path)
		{
			List<Texture> frames = new List<Texture>();
			string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_Hud_GifFrames", SanitizeFileName(selectedHudUi), SanitizeFileName(key));
			Directory.CreateDirectory(cacheDirectory);

			string[] cachedFrames = Directory.GetFiles(cacheDirectory, "frame_*.png");
			if (cachedFrames.Length > 0)
			{
				Array.Sort(cachedFrames, StringComparer.OrdinalIgnoreCase);
				foreach (string framePath in cachedFrames)
				{
					frames.Add(Game.CreateTextureFromFile(framePath));
				}
				animatedTextures[key] = frames;
				return;
			}

			using (System.Drawing.Image image = System.Drawing.Image.FromFile(path))
			{
				System.Drawing.Imaging.FrameDimension dimension = new System.Drawing.Imaging.FrameDimension(image.FrameDimensionsList[0]);
				int frameCount = image.GetFrameCount(dimension);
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

			animatedTextures[key] = frames;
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
