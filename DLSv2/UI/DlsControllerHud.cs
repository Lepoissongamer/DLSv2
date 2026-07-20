using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DLSv2.Core;
using DLSv2.Utils;
using Rage;
using Rage.Native;
using RAGENativeUI;
using RAGENativeUI.Elements;

namespace DLSv2.UI
{
	internal static class DlsControllerHud
	{
		private const float TextureWidth = 1000f;
		private const float TextureHeight = 400f;
		private const float SapphireTextureWidth = 1173f;
		private const float SapphireTextureHeight = 666f;
		private const float DefaultHudWidth = 550f;
		private const float DefaultHudHeight = 220f;
		private const float PlacementVisibleEdge = 30f;
		private const string SettingsSection = "Settings";
		private const string HudXKey = "LegacyHudX";
		private const string HudYKey = "LegacyHudY";
		private const string HudScaleKey = "LegacyHudScale";
		private const string HudEditKeyKey = "LegacyHudEditKey";
		private const string HudToggleKeyKey = "LegacyHudToggleKey";
		private const string HudToggleModifierKey = "LegacyHudToggleModifier";
		private const string HudUiKey = "LegacyHudUI";
		private const string HudVisibleKey = "LegacyHudVisible";
		private const string DefaultHudUi = "UI_OldDLS";
		private const float DefaultHudScale = 0.55f;
		private const float MinHudScale = 0.25f;
		private const float MaxHudScale = 1.25f;
		private static readonly string[] AvailableHudUis = new string[]
		{
			"UI_OldDLS",
			"Whelen CenCom Sapphire"
		};

		private static readonly object SyncRoot = new object();
		private static readonly string[] LayerNames = new string[]
		{
			"background",
			"horn_on", "horn_off", "manual_on", "manual_off", "wail_on", "wail_off", "yelp_on", "yelp_off",
			"ext1_on", "ext1_off", "ext2_on", "ext2_off", "hazard_on", "hazard_off", "lind_on", "lind_off",
			"rind_on", "rind_off", "s1_on", "s1_off", "s2_on", "s2_off", "s3_on", "s3_off",
			"taleft_on", "taleft_off", "taright_on", "taright_off", "tadiv_on", "tadiv_off", "tawarn_on", "tawarn_off",
			"intlt_on", "intlt_off", "sb_on", "sb_off", "blkt_on", "blkt_off",
			"3_l_on", "3_l_off", "3_c_on", "3_c_off", "3_r_on", "3_r_off",
			"4_l_on", "4_l_off", "4_cl_on", "4_cl_off", "4_cr_on", "4_cr_off", "4_r_on", "4_r_off",
			"5_l_on", "5_l_off", "5_cl_on", "5_cl_off", "5_c_on", "5_c_off", "5_cr_on", "5_cr_off", "5_r_on", "5_r_off",
			"6_l_on", "6_l_off", "6_el_on", "6_el_off", "6_cl_on", "6_cl_off", "6_cr_on", "6_cr_off", "6_er_on", "6_er_off", "6_r_on", "6_r_off"
		};

		private static bool renderHooked;
		private static bool texturesLoaded;
		private static bool texturesFailed;
		private static bool placementLoaded;
		private static bool pauseMenuActive;
		private static bool editMode;
		private static bool editKeyWasDown;
		private static bool toggleKeyWasDown;
		private static bool hudVisible = true;
		private static bool mouseDragging;
		private static bool mouseScaling;
		private static bool savePending;
		private static int saveCooldown;
		private static int screenWidth = 1920;
		private static int screenHeight = 1080;
		private static float hudX = -1f;
		private static float hudY = -1f;
		private static float hudScale = DefaultHudScale;
		private static float lastMouseX;
		private static float lastMouseY;
		private static Keys editKey = Keys.F10;
		private static Keys toggleKey = Keys.Oemcomma;
		private static KeyModifier toggleModifier = KeyModifier.Control;
		private static string selectedHudUi = DefaultHudUi;
		private static MenuPool editMenuPool;
		private static UIMenu editMenu;
		private static UIMenu positionMenu;
		private static UIMenuListItem uiSelectionItem;
		private static UIMenuItem coordinatesItem;
		private static UIMenuItem scaleItem;
		private static HudState currentState = new HudState();
		private static Dictionary<string, Texture> textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
		private static Dictionary<string, List<Texture>> animatedTextures = new Dictionary<string, List<Texture>>(StringComparer.OrdinalIgnoreCase);

		[DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		internal static void Draw(ManagedVehicle vehicle)
		{
			EnsureRenderHook();
			UpdateScreenSize();
			EnsurePlacementLoaded();
			ClampHudPlacementToScreen();
			ProcessHudToggleInput();

			if (!Settings.HUDENABLED || !hudVisible || IsPauseMenuActive() || vehicle == null || !vehicle.Vehicle)
			{
				if (editMenu != null)
				{
					editMenu.Visible = false;
				}
				editMode = false;
				lock (SyncRoot)
				{
					currentState.Visible = false;
				}
				return;
			}

			EnsureTexturesLoaded();
			ProcessPlacementInput();

			List<string> activeAudio = GetActiveAudioNames(vehicle);
			List<string> activeLights = GetActiveLightNames(vehicle);
			bool hornOn = ContainsAny(activeAudio, "HORN", "AIRHORN", "AIR HORN", "AH");
			SirenDisplay sirenDisplay = GetSirenDisplay(activeAudio, vehicle, vehicle.SirenOn, hornOn);

			HudState state = new HudState
			{
				Visible = true,
				Siren = sirenDisplay,
				LightStage = GetLightStage(vehicle, activeLights),
				HeadlightIntensity = GetHeadlightIntensity(vehicle, activeLights),
				TrafficAdvisor = GetTrafficAdvisorState(vehicle, activeLights),
				HornOn = hornOn,
				ManualOn = ContainsAny(activeAudio, "MAN", "MANUAL") && !ContainsAny(activeAudio, "COMMAND"),
				Ext1On = sirenDisplay == SirenDisplay.Ext1 || ContainsAny(activeAudio, "EXT1", "AUX1", "PIER", "PIERCER", "PHASER", "PRTY"),
				Ext2On = sirenDisplay == SirenDisplay.Ext2 || ContainsAny(activeAudio, "EXT2", "AUX2", "HI LO", "HILO", "HYPER", "WARN"),
				TakedownOn = IsTakedownActive(vehicle, activeLights),
				SteadyBurnOn = ContainsAny(activeLights, "SB", "STEADY", "BURN"),
				StandbyOn = ContainsAny(activeLights, "STBY", "STANDBY", "STAND BY"),
				BlackoutOn = ContainsAny(activeLights, "BLKT", "BLACKOUT", "BLACK OUT"),
				GrilleOn = ContainsAny(activeLights, "GRILLE", "GRILL"),
				WigWagOn = ContainsAny(activeLights, "WIGWAG", "WIG WAG", "WIG", "WAG"),
				LeftAlleyOn = activeLights.Any(IsLeftAlleyName),
				RightAlleyOn = activeLights.Any(IsRightAlleyName)
			};

			lock (SyncRoot)
			{
				currentState = state;
			}
		}

		private static void EnsureRenderHook()
		{
			if (renderHooked)
			{
				return;
			}

			Game.RawFrameRender += delegate(object sender, GraphicsEventArgs e)
			{
				Render(e.Graphics);
			};
			GameFiber.StartNew(UpdatePauseStateLoop, "DLS - Legacy HUD Pause Watcher");
			renderHooked = true;
		}

		private static void UpdatePauseStateLoop()
		{
			for (;;)
			{
				GameFiber.Yield();
				pauseMenuActive = Game.IsPaused || Game.Console.IsOpen || IsNativePauseMenuActive();
			}
		}

		private static void EnsureTexturesLoaded()
		{
			if (texturesLoaded || texturesFailed)
			{
				return;
			}

			string root = FindTextureRoot();
			if (root == null)
			{
				"DLS legacy HUD texture folder not found. Expected DLS\\UI near DLS.dll or GTA root.".ToLog(LogLevel.ERROR);
				texturesFailed = true;
				return;
			}

			try
			{
				if (IsSapphireUi())
				{
					LoadSapphireTextures(root);
					texturesLoaded = textures.ContainsKey("box");
				}
				else
				{
					foreach (string name in LayerNames)
					{
						string path = Path.Combine(root, name + ".png");
						if (File.Exists(path))
						{
							textures[name] = Game.CreateTextureFromFile(path);
						}
					}
					texturesLoaded = textures.ContainsKey("background");
				}
				texturesFailed = !texturesLoaded;
				("Loaded DLS legacy HUD textures from " + root).ToLog(texturesLoaded ? LogLevel.INFO : LogLevel.ERROR);
			}
			catch (Exception e)
			{
				("Failed to load DLS 1.0.4 HUD textures: " + e.Message).ToLog(LogLevel.ERROR);
				texturesFailed = true;
			}
		}

		private static void LoadSapphireTextures(string root)
		{
			foreach (string path in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
			{
				string key = GetTextureKey(root, path);
				textures[key] = Game.CreateTextureFromFile(path);
			}

			foreach (string path in Directory.GetFiles(root, "*.gif", SearchOption.AllDirectories))
			{
				string key = GetTextureKey(root, path);
				LoadAnimatedGifTexture(key, path);
			}
		}

		private static string GetTextureKey(string root, string path)
		{
			string relative = path.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			return Path.Combine(Path.GetDirectoryName(relative) ?? string.Empty, Path.GetFileNameWithoutExtension(relative)).Replace('\\', '/');
		}

		private static void LoadAnimatedGifTexture(string key, string path)
		{
			List<Texture> frames = new List<Texture>();
			string cacheDirectory = Path.Combine(Path.GetTempPath(), "DLS_Sapphire_GifFrames", SanitizeFileName(key));
			Directory.CreateDirectory(cacheDirectory);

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
			string dllDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			string current = Environment.CurrentDirectory;
			string[] candidates = new string[]
			{
				Path.Combine(dllDir, "UI", selectedHudUi),
				Path.Combine(dllDir, "DLS", "UI", selectedHudUi),
				Path.Combine(dllDir, "..", "UI", selectedHudUi),
				Path.Combine(current, "Plugins", "DLS", "UI", selectedHudUi),
				Path.Combine(current, "DLS", "UI", selectedHudUi)
			};

			foreach (string candidate in candidates)
			{
				string full = Path.GetFullPath(candidate);
				if (File.Exists(Path.Combine(full, IsSapphireUi() ? "box.png" : "background.png")))
				{
					return full;
				}
			}

			return null;
		}

		private static void UpdateScreenSize()
		{
			try
			{
				int width = screenWidth;
				int height = screenHeight;
				NativeFunction.Natives.GET_ACTUAL_SCREEN_RESOLUTION(ref width, ref height);
				if (width > 0 && height > 0)
				{
					screenWidth = width;
					screenHeight = height;
				}
			}
			catch
			{
			}
		}

		private static void Render(Graphics graphics)
		{
			HudState state;
			lock (SyncRoot)
			{
				state = currentState;
			}

			if (!state.Visible || !texturesLoaded)
			{
				return;
			}

			if (IsPauseMenuActive())
			{
				return;
			}

			float x = GetResolvedHudX();
			float y = GetResolvedHudY();
			float width = GetHudTextureWidth() * hudScale;
			float height = GetHudTextureHeight() * hudScale;

			if (IsSapphireUi())
			{
				DrawSapphireHud(graphics, state, x, y, width, height);
				return;
			}

			DrawLayer(graphics, "background", x, y, width, height);
			DrawHeadlightIntensityLayers(graphics, state, x, y, width, height);
			DrawSirenLayers(graphics, state, x, y, width, height);
			DrawLightStageLayers(graphics, state, x, y, width, height);
			DrawTrafficAdvisorLayers(graphics, state, x, y, width, height);
			DrawLayer(graphics, state.HornOn ? "horn_on" : "horn_off", x, y, width, height);
			DrawLayer(graphics, state.SteadyBurnOn ? "sb_on" : "sb_off", x, y, width, height);
			DrawLayer(graphics, state.TakedownOn ? "intlt_on" : "intlt_off", x, y, width, height);
			DrawLayer(graphics, state.ManualOn ? "manual_on" : "manual_off", x, y, width, height);
			DrawLayer(graphics, state.BlackoutOn ? "blkt_on" : "blkt_off", x, y, width, height);
		}

		private static void DrawHeadlightIntensityLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			DrawLayer(graphics, state.HeadlightIntensity >= 3 ? "hazard_on" : "hazard_off", x, y, width, height);
			DrawLayer(graphics, state.HeadlightIntensity == 1 ? "lind_on" : "lind_off", x, y, width, height);
			DrawLayer(graphics, state.HeadlightIntensity == 2 ? "rind_on" : "rind_off", x, y, width, height);
		}

		private static void DrawSirenLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			DrawLayer(graphics, state.Siren == SirenDisplay.Wail ? "wail_on" : "wail_off", x, y, width, height);
			DrawLayer(graphics, state.Siren == SirenDisplay.Yelp ? "yelp_on" : "yelp_off", x, y, width, height);
			DrawLayer(graphics, state.Ext1On ? "ext1_on" : "ext1_off", x, y, width, height);
			DrawLayer(graphics, state.Ext2On ? "ext2_on" : "ext2_off", x, y, width, height);
		}

		private static void DrawLightStageLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			DrawLayer(graphics, state.LightStage == 1 ? "s1_on" : "s1_off", x, y, width, height);
			DrawLayer(graphics, state.LightStage == 2 ? "s2_on" : "s2_off", x, y, width, height);
			DrawLayer(graphics, state.LightStage >= 3 ? "s3_on" : "s3_off", x, y, width, height);
		}

		private static void DrawTrafficAdvisorLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			DrawLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Left ? "taleft_on" : "taleft_off", x, y, width, height);
			DrawLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Split ? "tadiv_on" : "tadiv_off", x, y, width, height);
			DrawLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Right ? "taright_on" : "taright_off", x, y, width, height);
			DrawLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Warn ? "tawarn_on" : "tawarn_off", x, y, width, height);

			string[] segments = new string[] { "6_l", "6_el", "6_cl", "6_cr", "6_er", "6_r" };
			bool[] active = GetTrafficAdvisorSegments(state.TrafficAdvisor);
			for (int i = 0; i < segments.Length; i++)
			{
				DrawLayer(graphics, segments[i] + (active[i] ? "_on" : "_off"), x, y, width, height);
			}
		}

		private static bool[] GetTrafficAdvisorSegments(TrafficAdvisorState state)
		{
			bool[] active = new bool[6];
			int step = ((Environment.TickCount & int.MaxValue) / 180) % 6;
			if (state == TrafficAdvisorState.Left)
			{
				active[5 - step] = true;
			}
			else if (state == TrafficAdvisorState.Right)
			{
				active[step] = true;
			}
			else if (state == TrafficAdvisorState.Split)
			{
				int outward = step % 3;
				active[2 - outward] = true;
				active[3 + outward] = true;
			}
			else if (state == TrafficAdvisorState.Warn)
			{
				bool flash = (((Environment.TickCount & int.MaxValue) / 350) % 2) == 0;
				for (int i = 0; i < active.Length; i++)
				{
					active[i] = flash;
				}
			}
			return active;
		}

		private static void DrawLayer(Graphics graphics, string name, float x, float y, float width, float height)
		{
			Texture texture;
			if (!textures.TryGetValue(name, out texture) || texture == null)
			{
				return;
			}

			graphics.DrawTexture(texture, new Vector2(x, y), new Vector2(width, height), 0f, 0f, 1f, 1f, 0f, new Vector2(0f, 0f));
		}

		private static void DrawSapphireHud(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			DrawLayer(graphics, "box", x, y, width, height);

			DrawSapphireLayer(graphics, state.LightStage > 0 ? "Master_On" : "Master_Off", x, y, width, height, 64f, 220f, 297f, 242f);
			DrawSapphireTopButtons(graphics, state, x, y, width, height);
			DrawSapphireSelector(graphics, state, x, y, width, height);
			DrawSapphireTa(graphics, state, x, y, width, height);

			DrawSapphireLayer(graphics, state.ManualOn ? "button/Man_on" : "button/Man_Off", x, y, width, height, 742f, 224f, 222f, 105f);
			DrawSapphireLayer(graphics, state.HornOn ? "button/Horn_On" : "button/Horn_Off", x, y, width, height, 742f, 337f, 222f, 105f);
		}

		private static void DrawSapphireTopButtons(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			const float topY = 91f;
			const float topButtonWidth = 116f;
			const float topButtonHeight = 88f;
			DrawSapphireLayer(graphics, state.BlackoutOn ? "button/Pwr_On" : "button/LowPwr_Off", x, y, width, height, 88f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.GrilleOn ? "button/grille_on" : "button/grille_Off", x, y, width, height, 214f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.LeftAlleyOn ? "button/LeftAlley_on" : "button/LeftAlley_off", x, y, width, height, 340f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.TakedownOn ? "button/TakeDown_On" : "button/TakeDown_off", x, y, width, height, 466f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.RightAlleyOn ? "button/RightAlley_On" : "button/RightAlley_Off", x, y, width, height, 592f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.LightStage == 1 ? "button/Mode1_ON" : "button/mode1_Off", x, y, width, height, 718f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.LightStage == 2 ? "button/Mode2_On" : "button/mode2_Off", x, y, width, height, 844f, topY, topButtonWidth, topButtonHeight);
			DrawSapphireLayer(graphics, state.LightStage >= 3 ? "button/Modfe3_On" : "button/mode3_Off", x, y, width, height, 970f, topY, topButtonWidth, topButtonHeight);
		}

		private static void DrawSapphireSelector(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			string selector = "button/Select_HF";
			if (state.ManualOn)
			{
				selector = "button/Select_MAN";
			}
			else if (state.Siren == SirenDisplay.Wail)
			{
				selector = "button/Select_T1";
			}
			else if (state.Siren == SirenDisplay.Yelp)
			{
				selector = "button/Select_T2";
			}
			else if (state.Siren == SirenDisplay.Ext1 || state.Siren == SirenDisplay.Ext2)
			{
				selector = "button/Select_T3";
			}

			DrawSapphireCenteredLayer(graphics, selector, x, y, width, height, 557f, 337f);
		}

		private static void DrawSapphireTa(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (state.TrafficAdvisor == TrafficAdvisorState.Left)
			{
				DrawSapphireAnimatedLayer(graphics, "ta/ta_left", x, y, width, height, 76f, 494f, 401f, 88f);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Right)
			{
				DrawSapphireAnimatedLayer(graphics, "ta/ta_right", x, y, width, height, 76f, 494f, 401f, 88f);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Split)
			{
				DrawSapphireAnimatedLayer(graphics, "ta/ta_diverge", x, y, width, height, 76f, 494f, 401f, 88f);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Warn)
			{
				DrawSapphireAnimatedLayer(graphics, "ta/center", x, y, width, height, 76f, 494f, 401f, 88f);
			}
			else
			{
				DrawSapphireLayer(graphics, "ta/off", x, y, width, height, 76f, 494f, 401f, 88f);
			}

			DrawSapphireLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Left || state.TrafficAdvisor == TrafficAdvisorState.Split ? "button/Left_On" : "button/Left_Arrow_Off", x, y, width, height, 502f, 496f, 165f, 86f);
			DrawSapphireLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Right || state.TrafficAdvisor == TrafficAdvisorState.Split ? "button/Right_On" : "button/Right_Arrow_Off", x, y, width, height, 704f, 496f, 165f, 86f);
			DrawSapphireLayer(graphics, state.TrafficAdvisor == TrafficAdvisorState.Warn ? "button/Flash_On" : "button/Flash_Arrow_Off", x, y, width, height, 906f, 496f, 165f, 86f);
		}

		private static void DrawSapphireLayer(Graphics graphics, string name, float x, float y, float width, float height, float layerX, float layerY, float layerWidth, float layerHeight)
		{
			float scaleX = width / SapphireTextureWidth;
			float scaleY = height / SapphireTextureHeight;
			DrawLayer(graphics, name, x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
		}

		private static void DrawSapphireCenteredLayer(Graphics graphics, string name, float x, float y, float width, float height, float centerX, float centerY)
		{
			Texture texture;
			if (!textures.TryGetValue(name, out texture) || texture == null)
			{
				return;
			}

			float sourceWidth;
			float sourceHeight;
			if (!GetSapphireTextureDimensions(name, out sourceWidth, out sourceHeight))
			{
				return;
			}

			float scaleX = width / SapphireTextureWidth;
			float scaleY = height / SapphireTextureHeight;
			float layerWidth = sourceWidth * scaleX;
			float layerHeight = sourceHeight * scaleY;
			graphics.DrawTexture(texture, new Vector2(x + centerX * scaleX - layerWidth / 2f, y + centerY * scaleY - layerHeight / 2f), new Vector2(layerWidth, layerHeight), 0f, 0f, 1f, 1f, 0f, new Vector2(0f, 0f));
		}

		private static bool GetSapphireTextureDimensions(string name, out float width, out float height)
		{
			if (string.Equals(name, "button/Select_HF", StringComparison.OrdinalIgnoreCase))
			{
				width = 181f;
				height = 175f;
				return true;
			}
			if (string.Equals(name, "button/Select_MAN", StringComparison.OrdinalIgnoreCase))
			{
				width = 169f;
				height = 189f;
				return true;
			}
			if (string.Equals(name, "button/Select_T1", StringComparison.OrdinalIgnoreCase))
			{
				width = 174f;
				height = 174f;
				return true;
			}
			if (string.Equals(name, "button/Select_T2", StringComparison.OrdinalIgnoreCase))
			{
				width = 182f;
				height = 174f;
				return true;
			}
			if (string.Equals(name, "button/Select_T3", StringComparison.OrdinalIgnoreCase))
			{
				width = 174f;
				height = 180f;
				return true;
			}

			width = 0f;
			height = 0f;
			return false;
		}

		private static void DrawSapphireAnimatedLayer(Graphics graphics, string name, float x, float y, float width, float height, float layerX, float layerY, float layerWidth, float layerHeight)
		{
			List<Texture> frames;
			if (!animatedTextures.TryGetValue(name, out frames) || frames.Count == 0)
			{
				DrawSapphireLayer(graphics, name, x, y, width, height, layerX, layerY, layerWidth, layerHeight);
				return;
			}

			int frameIndex = ((Environment.TickCount & int.MaxValue) / 120) % frames.Count;
			float scaleX = width / SapphireTextureWidth;
			float scaleY = height / SapphireTextureHeight;
			graphics.DrawTexture(frames[frameIndex], new Vector2(x + layerX * scaleX, y + layerY * scaleY), new Vector2(layerWidth * scaleX, layerHeight * scaleY), 0f, 0f, 1f, 1f, 0f, new Vector2(0f, 0f));
		}

		private static void EnsurePlacementLoaded()
		{
			if (placementLoaded)
			{
				return;
			}

			hudScale = Clamp(ReadFloatSetting(HudScaleKey, DefaultHudScale), MinHudScale, MaxHudScale);
			hudX = ReadFloatSetting(HudXKey, -1f);
			hudY = ReadFloatSetting(HudYKey, -1f);
			editKey = ReadKeySetting(HudEditKeyKey, Keys.F10);
			toggleKey = ReadKeySetting(HudToggleKeyKey, Keys.Oemcomma);
			toggleModifier = ReadModifierSetting(HudToggleModifierKey, KeyModifier.Control);
			selectedHudUi = ReadHudUiSetting();
			hudVisible = ReadBoolSetting(HudVisibleKey, true);
			placementLoaded = true;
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

			selectedHudUi = nextUi;
			ReloadTextures();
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
			UpdateEditMenuItems();
			editMenuPool.ProcessMenus();
		}

		private static void UpdateEditMenuItems()
		{
			if (coordinatesItem == null || scaleItem == null)
			{
				return;
			}

			coordinatesItem.RightLabel = string.Format(System.Globalization.CultureInfo.InvariantCulture, "X {0:0} / Y {1:0}", GetResolvedHudX(), GetResolvedHudY());
			scaleItem.RightLabel = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}", hudScale);
		}

		private static bool IsSapphireUi()
		{
			return string.Equals(selectedHudUi, "Whelen CenCom Sapphire", StringComparison.OrdinalIgnoreCase);
		}

		private static float GetHudTextureWidth()
		{
			return IsSapphireUi() ? SapphireTextureWidth : TextureWidth;
		}

		private static float GetHudTextureHeight()
		{
			return IsSapphireUi() ? SapphireTextureHeight : TextureHeight;
		}

		private static bool IsPositionEditActive()
		{
			return positionMenu != null && positionMenu.Visible;
		}

		private static void ReloadTextures()
		{
			textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
			animatedTextures = new Dictionary<string, List<Texture>>(StringComparer.OrdinalIgnoreCase);
			texturesLoaded = false;
			texturesFailed = false;
			EnsureTexturesLoaded();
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
			return hudX < 0f ? screenWidth - GetHudTextureWidth() * hudScale : hudX;
		}

		private static float GetResolvedHudY()
		{
			return hudY < 0f ? screenHeight - GetHudTextureHeight() * hudScale : hudY;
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

		private static List<string> GetActiveLightNames(ManagedVehicle vehicle)
		{
			List<string> names = vehicle.LightModes.Values.Where((x) => x.Enabled).Select((x) => x.BaseMode.Name).ToList();

			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values.Where((x) => x.Enabled))
			{
				string groupName = group.BaseControlGroup.Name;
				names.Add(groupName);
				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						LightModeSelection selection = group.BaseControlGroup.Modes[index];
						names.Add(groupName + " " + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
						if (selection.Modes != null)
						{
							foreach (string mode in selection.Modes)
							{
								names.Add(mode);
								names.Add(groupName + " " + mode);
							}
						}
					}
				}
			}

			return names;
		}

		private static List<string> GetActiveAudioNames(ManagedVehicle vehicle)
		{
			List<string> names = vehicle.AudioModes.Values.Where((x) => x.Enabled || x.EnabledByTrigger).Select((x) => x.BaseMode.Name).ToList();

			foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values.Where((x) => x.Enabled))
			{
				string groupName = group.BaseControlGroup.Name;
				names.Add(groupName);
				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						AudioModeSelection selection = group.BaseControlGroup.Modes[index];
						names.Add(groupName + " " + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
						if (selection.Modes != null)
						{
							foreach (string mode in selection.Modes)
							{
								names.Add(mode);
								names.Add(groupName + " " + mode);
							}
						}
					}
				}
			}

			return names;
		}

		private static SirenDisplay GetSirenDisplay(List<string> activeAudio, ManagedVehicle vehicle, bool sirenOn, bool hornOn)
		{
			SirenDisplay controlGroupDisplay = GetSirenDisplayFromControlGroup(vehicle);
			if (controlGroupDisplay != SirenDisplay.Off)
			{
				return controlGroupDisplay;
			}

			SirenDisplay audioDisplay = GetSirenDisplayFromNames(activeAudio);
			if (audioDisplay != SirenDisplay.Off && (!hornOn || !ContainsAny(activeAudio, "SIREN_HORN", "SIREN HORN")))
			{
				return audioDisplay;
			}

			return sirenOn && !hornOn ? SirenDisplay.Wail : SirenDisplay.Off;
		}

		private static SirenDisplay GetSirenDisplayFromControlGroup(ManagedVehicle vehicle)
		{
			if (vehicle == null)
			{
				return SirenDisplay.Off;
			}

			foreach (AudioControlGroupInstance group in vehicle.AudioControlGroups.Values.Where((x) => x.Enabled))
			{
				if (Normalize(group.BaseControlGroup.Name) != "SIREN")
				{
					continue;
				}

				foreach (int index in group.ActiveIndexes)
				{
					if (index >= 0 && index < group.BaseControlGroup.Modes.Count)
					{
						SirenDisplay display = GetSirenDisplayFromNames(group.BaseControlGroup.Modes[index].Modes);
						if (display != SirenDisplay.Off)
						{
							return display;
						}
					}
				}
			}

			return SirenDisplay.Off;
		}

		private static SirenDisplay GetSirenDisplayFromNames(IEnumerable<string> names)
		{
			if (ContainsAny(names, "SIREN4", "SIREN 4", "EXT2", "AUX2"))
			{
				return SirenDisplay.Ext2;
			}
			if (ContainsAny(names, "SIREN3", "SIREN 3", "EXT1", "AUX1", "WARN", "WARNING"))
			{
				return SirenDisplay.Ext1;
			}
			if (ContainsAny(names, "SIREN2", "SIREN 2", "YELP", "YLP"))
			{
				return SirenDisplay.Yelp;
			}
			if (ContainsAny(names, "SIREN1", "SIREN 1", "WAIL", "WL"))
			{
				return SirenDisplay.Wail;
			}

			return SirenDisplay.Off;
		}

		private static bool IsTakedownActive(ManagedVehicle vehicle, List<string> activeLights)
		{
			if (ContainsAny(activeLights, "TAKEDOWN", "TAKE DOWN", "TKD", "TD"))
			{
				return true;
			}

			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values.Where((x) => x.Enabled))
			{
				if (ContainsAny(new string[] { group.BaseControlGroup.Name }, "TAKEDOWN", "TAKE DOWN", "TKD", "TD"))
				{
					return true;
				}
			}

			return false;
		}

		private static int GetHeadlightIntensity(ManagedVehicle vehicle, List<string> activeLights)
		{
			if (ContainsAny(activeLights, "INTENSITY3", "INTENSITY 3", "LIGHTINTENSITY3", "LIGHT INTENSITY 3", "HEADLIGHT3", "HEADLIGHT 3", "HIGHBEAM", "HIGH BEAM", "BRIGHT"))
			{
				return 3;
			}
			if (ContainsAny(activeLights, "INTENSITY2", "INTENSITY 2", "LIGHTINTENSITY2", "LIGHT INTENSITY 2", "HEADLIGHT2", "HEADLIGHT 2", "LOWBEAM", "LOW BEAM"))
			{
				return 2;
			}
			if (ContainsAny(activeLights, "INTENSITY1", "INTENSITY 1", "LIGHTINTENSITY1", "LIGHT INTENSITY 1", "HEADLIGHT1", "HEADLIGHT 1", "HEADLIGHT", "HEAD LIGHT"))
			{
				return 1;
			}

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

		private static int GetLightStage(ManagedVehicle vehicle, List<string> activeLights)
		{
			int stageFromGroup = GetStageFromControlGroups(vehicle);
			if (stageFromGroup > 0)
			{
				return stageFromGroup;
			}

			if (ContainsAny(activeLights, "STAGE3", "STAGE 3", "S3", "CODE3", "CODE 3", "PRIMARY", "PRIM"))
			{
				return 3;
			}
			if (ContainsAny(activeLights, "STAGE2", "STAGE 2", "S2", "SECONDARY", "SEC"))
			{
				return 2;
			}
			if (ContainsAny(activeLights, "STAGE1", "STAGE 1", "S1"))
			{
				return 1;
			}

			return 0;
		}

		private static int GetStageFromControlGroups(ManagedVehicle vehicle)
		{
			foreach (LightControlGroupInstance group in vehicle.LightControlGroups.Values.Where((x) => x.Enabled))
			{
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
						if (selection != null && selection.Modes != null && selection.Modes.Any(IsStageModeName))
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
			if (ContainsAny(names, "STAGE3", "STAGE 3", "S3", "CODE3", "CODE 3"))
			{
				return 3;
			}
			if (ContainsAny(names, "STAGE2", "STAGE 2", "S2", "CODE2", "CODE 2"))
			{
				return 2;
			}
			if (ContainsAny(names, "STAGE1", "STAGE 1", "S1", "CODE1", "CODE 1"))
			{
				return 1;
			}
			return 0;
		}

		private static TrafficAdvisorState GetTrafficAdvisorState(ManagedVehicle vehicle, List<string> activeLights)
		{
			List<string> taNames = activeLights.Where(IsTrafficAdvisorName).ToList();
			if (taNames.Count > 0)
			{
				if (ContainsAny(taNames, "WARN", "WARNING"))
				{
					return TrafficAdvisorState.Warn;
				}
				if (ContainsAny(taNames, "LEFT", "LFT", "TOLEFT", "LEFTARROW"))
				{
					return TrafficAdvisorState.Left;
				}
				if (ContainsAny(taNames, "RIGHT", "RGT", "RHT", "TORIGHT", "RIGHTARROW"))
				{
					return TrafficAdvisorState.Right;
				}
				if (ContainsAny(taNames, "CENTER", "CENTRE", "CNTR", "CEN", "SPLIT", "DIV", "DIVERGE", "OUT", "IN", "BOTH"))
				{
					return TrafficAdvisorState.Split;
				}
			}

			if (vehicle.IndStatus == VehicleIndicatorLightsStatus.LeftOnly)
			{
				return TrafficAdvisorState.Left;
			}
			if (vehicle.IndStatus == VehicleIndicatorLightsStatus.RightOnly)
			{
				return TrafficAdvisorState.Right;
			}
			if (vehicle.IndStatus == VehicleIndicatorLightsStatus.Both)
			{
				return TrafficAdvisorState.Warn;
			}

			return taNames.Count > 0 ? TrafficAdvisorState.Warn : TrafficAdvisorState.Off;
		}

		private static bool IsTrafficAdvisorName(string value)
		{
			string normalized = Normalize(value);
			if (string.IsNullOrEmpty(normalized))
			{
				return false;
			}
			if (normalized.Contains("TAKEDOWN") || normalized == "TD" || normalized == "TKD")
			{
				return false;
			}
			return normalized == "TA" || normalized.StartsWith("TA", StringComparison.Ordinal) || normalized.Contains("TRAFFIC") || normalized.Contains("ADVISOR") || normalized.Contains("ARROW") || normalized.Contains("DIRECTIONAL");
		}

		private static bool IsLeftAlleyName(string value)
		{
			string normalized = Normalize(value);
			return normalized == "LA" || normalized == "LAANDRA" || normalized == "LARA" || normalized == "LEFTALLEY" || normalized.Contains("LEFTALLEY");
		}

		private static bool IsRightAlleyName(string value)
		{
			string normalized = Normalize(value);
			return normalized == "RA" || normalized == "LAANDRA" || normalized == "LARA" || normalized == "RIGHTALLEY" || normalized.Contains("RIGHTALLEY");
		}

		private static bool ContainsAny(IEnumerable<string> values, params string[] tokens)
		{
			foreach (string value in values)
			{
				string normalized = Normalize(value);
				foreach (string token in tokens)
				{
					if (normalized.Contains(Normalize(token)))
					{
						return true;
					}
				}
			}

			return false;
		}

		private static string Normalize(string value)
		{
			return string.IsNullOrEmpty(value) ? string.Empty : value.Replace("_", string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpperInvariant();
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

		private struct HudState
		{
			public bool Visible;
			public SirenDisplay Siren;
			public int LightStage;
			public int HeadlightIntensity;
			public TrafficAdvisorState TrafficAdvisor;
			public bool HornOn;
			public bool ManualOn;
			public bool Ext1On;
			public bool Ext2On;
			public bool TakedownOn;
			public bool SteadyBurnOn;
			public bool StandbyOn;
			public bool BlackoutOn;
			public bool GrilleOn;
			public bool WigWagOn;
			public bool LeftAlleyOn;
			public bool RightAlleyOn;
		}

		private enum SirenDisplay
		{
			Off,
			Wail,
			Yelp,
			Ext1,
			Ext2
		}

		private enum TrafficAdvisorState
		{
			Off,
			Left,
			Right,
			Split,
			Warn
		}

		private enum KeyModifier
		{
			None,
			Shift,
			Control,
			Alt,
			ControlShift
		}
	}
}
