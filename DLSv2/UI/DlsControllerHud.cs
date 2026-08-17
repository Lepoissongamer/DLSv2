using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using DLSv2.Core;
using DLSv2.Utils;
using Rage;
using Rage.Native;
using RAGENativeUI;
using RAGENativeUI.Elements;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private const float TextureWidth = 1000f;
		private const float TextureHeight = 400f;
		private const float SapphireTextureWidth = 1024f;
		private const float SapphireTextureHeight = 537f;
		private const float SoundOffTextureWidth = 1326f;
		private const float SoundOffTextureHeight = 667f;
		private const float CoreSTextureWidth = 1541f;
		private const float CoreSTextureHeight = 815f;
		private const float SmartControllerTextureWidth = 1300f;
		private const float SmartControllerTextureHeight = 621f;
		private const float DefaultHudWidth = 550f;
		private const float DefaultHudHeight = 220f;
		private const float PlacementVisibleEdge = 30f;
		private const string SettingsSection = Settings.UiSettingsSection;
		private const string HudXKey = "LegacyHudX";
		private const string HudYKey = "LegacyHudY";
		private const string HudScaleKey = "LegacyHudScale";
		private const string HudEditKeyKey = "LegacyHudEditKey";
		private const string HudToggleKeyKey = "UiToggleKey";
		private const string HudToggleModifierKey = "UiToggleModifier";
		private const string HudUiKey = "LegacyHudUI";
		private const string HudVisibleKey = "LegacyHudVisible";
		private const string HudPlacementsKey = "LegacyHudPlacements";
		private const string DefaultHudUi = "UI_OldDLS";
		private const float DefaultHudScale = 0.55f;
		private const float MinHudScale = 0.25f;
		private const float MaxHudScale = 1.25f;
		private const int ScreenSizeRefreshInterval = 1000;
		private const int HeadlightRefreshInterval = 100;
		private static readonly string[] AvailableHudUis = UiInstallation.GetAvailableUiNames();

		private static readonly object SyncRoot = new object();
		private const string OldDlsBaseKey = "__olddls_base";
		private static readonly string[] LayerNames = new string[]
		{
			"background",
			"horn_on", "horn_off", "manual_on", "manual_off", "wail_on", "wail_off", "yelp_on", "yelp_off",
			"ext1_on", "ext1_off", "ext2_on", "ext2_off", "hazard_on", "hazard_off", "lind_on", "lind_off",
			"rind_on", "rind_off", "s1_on", "s1_off", "s2_on", "s2_off", "s3_on", "s3_off",
			"taleft_on", "taleft_off", "taright_on", "taright_off", "tadiv_on", "tadiv_off", "tawarn_on", "tawarn_off",
			"intlt_on", "intlt_off", "sb_on", "sb_off", "blkt_on", "blkt_off",
			"6_l_on", "6_l_off", "6_el_on", "6_el_off", "6_cl_on", "6_cl_off", "6_cr_on", "6_cr_off", "6_er_on", "6_er_off", "6_r_on", "6_r_off"
		};
		private static readonly string[] OldDlsOffLayers = new string[]
		{
			"horn_off", "manual_off", "wail_off", "yelp_off", "ext1_off", "ext2_off",
			"hazard_off", "lind_off", "rind_off", "s1_off", "s2_off", "s3_off",
			"taleft_off", "taright_off", "tadiv_off", "tawarn_off",
			"intlt_off", "sb_off", "blkt_off",
			"6_l_off", "6_el_off", "6_cl_off", "6_cr_off", "6_er_off", "6_r_off"
		};
		private static readonly string[] TrafficAdvisorSegmentNames = new string[] { "6_l", "6_el", "6_cl", "6_cr", "6_er", "6_r" };
		private static readonly bool[] trafficAdvisorSegments = new bool[6];
		private static readonly HashSet<string> reusableActiveAudio = new HashSet<string>(StringComparer.Ordinal);
		private static readonly HashSet<string> reusableActiveLights = new HashSet<string>(StringComparer.Ordinal);
		private static readonly HashSet<string> reusableNormalizedNames = new HashSet<string>(StringComparer.Ordinal);
		private static readonly HashSet<string> reusableTaNames = new HashSet<string>(StringComparer.Ordinal);
		private static readonly string[] HornTokens = { "HORN", "AIRHORN", "AH" };
		private static readonly string[] ManualTokens = { "MAN", "MANUAL" };
		private static readonly string[] CommandTokens = { "COMMAND" };
		private static readonly string[] Ext1AudioTokens = { "EXT1", "AUX1", "PIER", "PIERCER", "PHASER", "PRTY" };
		private static readonly string[] Ext2AudioTokens = { "EXT2", "AUX2", "HILO", "HYPER", "WARN" };
		private static readonly string[] SirenHornTokens = { "SIRENHORN" };
		private static readonly string[] SteadyBurnTokens = { "SB", "STEADY", "BURN" };
		private static readonly string[] CruiseTokens = { "CRUISE", "CRS" };
		private static readonly string[] StandbyTokens = { "STBY", "STANDBY" };
		private static readonly string[] BlackoutTokens = { "BLKT", "BLACKOUT" };
		private static readonly string[] GrilleTokens = { "GRILLE", "GRILL" };
		private static readonly string[] WigWagTokens = { "WIGWAG", "WIG", "WAG" };
		private static readonly string[] TakedownTokens = { "TAKEDOWN", "TKDWN", "TKDN", "TKD", "TD" };
		private static readonly string[] Intensity3Tokens = { "INTENSITY3", "LIGHTINTENSITY3", "HEADLIGHT3", "HIGHBEAM", "BRIGHT" };
		private static readonly string[] Intensity2Tokens = { "INTENSITY2", "LIGHTINTENSITY2", "HEADLIGHT2", "LOWBEAM" };
		private static readonly string[] Intensity1Tokens = { "INTENSITY1", "LIGHTINTENSITY1", "HEADLIGHT1", "HEADLIGHT" };
		private static readonly string[] Stage3Tokens = { "STAGE3", "S3", "CODE3", "PRIMARY", "PRIM", "1C3", "2C3", "C3" };
		private static readonly string[] Stage2Tokens = { "STAGE2", "S2", "SECONDARY", "SEC", "AltFull" };
		private static readonly string[] Stage1Tokens = { "STAGE1", "S1", "AltRear" };
		private static readonly string[] Stage3ExactTokens = { "STAGE3", "S3", "CODE3", "1C3","2C3", "C3" };
		private static readonly string[] Stage2ExactTokens = { "STAGE2", "S2", "CODE2", "AltFull" };
		private static readonly string[] Stage1ExactTokens = { "STAGE1", "S1", "CODE1", "AltRear" };
		private static readonly string[] Siren4Tokens = { "SIREN4", "EXT2", "AUX2" };
		private static readonly string[] Siren3Tokens = { "SIREN3", "EXT1", "AUX1", "WARN", "WARNING" };
		private static readonly string[] Siren2Tokens = { "SIREN2", "YELP", "YLP" };
		private static readonly string[] Siren1Tokens = { "SIREN1", "WAIL", "WL" };
		private static readonly string[] TaWarnTokens = { "WARN", "WARNING", "CAUTION" };
		private static readonly string[] TaLeftTokens = { "LEFT", "LFT", "TOLEFT", "LEFTARROW" };
		private static readonly string[] TaRightTokens = { "RIGHT", "RGT", "RHT", "TORIGHT", "RIGHTARROW" };
		private static readonly string[] TaSplitTokens = { "CENTER", "CENTRE", "CNTR", "CEN", "SPLIT", "DIV", "DIVERGE", "OUT", "BOTH" };
		private static readonly string[] CoreRadioTokens = { "RAD", "RADIO", "RADIOREBROADCAST" };
		private static readonly string[] CoreHandsFreeTokens = { "HF", "HANDSFREE" };
		private static readonly string[] CoreSceneRearTokens = { "SCENER", "SCENEREAR", "REARSCENE" };
		private static readonly string[] CoreFurryTokens = { "FURRY", "FURMISSILE", "FURRYMISSILE" };
		private static readonly string[] CoreOfficerDownTokens = { "OFFICER", "OFFICERDOWN" };
		private static readonly string[] CoreVoiceMessageTokens = { "VM", "VOICEMESSAGE" };
		private static readonly string[] CoreArgesTokens = { "ARGES", "ARGESSWEEP" };
		private static readonly string[] CorePinDropTokens = { "PINDROP" };
		private static readonly string[] CoreFlashTokens = { "FLASH", "TAFLASH" };
		private static readonly string[] CoreDviTokens = { "DVI", "DYNAMICVARIABLEINTENSITY" };
		private static readonly string[] PaTokens = { "PA", "PUBLICADDRESS" };
		private static readonly string[] OverrideTokens = { "OVRRDE", "OVERRIDE" };
		private static readonly string[] LowPowerTokens = { "LOWPWR", "LOWPOWER" };
		private static readonly string[] GunLockTokens = { "GUNLCK", "GUNLOCK", "GUNRELEASE" };
		private static readonly string[] LrcoTokens = { "LRCO", "LEFTREARCUTOFF" };
		private static readonly string[] WarningTokens = { "WARN", "WARNING" };
		private static readonly string[] DimTokens = { "DIM", "DIMMER" };
		private static readonly string[] FloodTokens = { "FLOOD", "FLOODLIGHT", "FLOODLIGHTS" };
		private static readonly string[] RumblerTokens = { "RMBLR", "RUMBLER" };
		private static readonly string[] TrunkTokens = { "TRUNK", "HATCH", "DECKLID" };

		private static bool renderHooked;
		private static bool texturesLoaded;
		private static bool texturesFailed;
		private static bool placementLoaded;
		private static bool pauseMenuActive;
		private static bool editMode;
		private static bool editKeyWasDown;
		private static bool toggleKeyWasDown;
		private static bool hudVisible = true;
		private static bool savePending;
		private static bool placementNeedsClamp = true;
		private static volatile bool shutdownRequested;
		private static int stateDirty = 1;
		private static bool headlightControlledByMode;
		private static int saveCooldown;
		private static int lastScreenSizeRefresh;
		private static int lastHeadlightRefresh;
		private static int cachedNativeHeadlightIntensity;
		private static int screenWidth = 1920;
		private static int screenHeight = 1080;
		private static float hudX = -1f;
		private static float hudY = -1f;
		private static float hudScale = DefaultHudScale;
		private static float lastMenuHudX = float.NaN;
		private static float lastMenuHudY = float.NaN;
		private static float lastMenuHudScale = float.NaN;
		private static Keys editKey = Keys.F10;
		private static Keys toggleKey = Keys.Oemcomma;
		private static KeyModifier toggleModifier = KeyModifier.Control;
		private static string selectedHudUi = DefaultHudUi;
		private static ManagedVehicle lastStateVehicle;
		private static MenuPool editMenuPool;
		private static UIMenu editMenu;
		private static UIMenu positionMenu;
		private static UIMenuCheckboxItem hudVisibilityItem;
		private static UIMenuListItem uiSelectionItem;
		private static UIMenuItem coordinatesItem;
		private static UIMenuItem scaleItem;
		private static HudState currentState = new HudState();
		private static Dictionary<string, Texture> textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
		private static Dictionary<string, HudAnimation> animatedTextures = new Dictionary<string, HudAnimation>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, HudTextureCache> textureCaches = new Dictionary<string, HudTextureCache>(StringComparer.OrdinalIgnoreCase);
		private static SapphireTextureSet sapphireTextureSet;
		private static SapphireLayout sapphireLayout;
		private static SoundOffTextureSet soundOffTextureSet;
		private static SoundOffLayout soundOffLayout;
		private static CoreSTextureSet coreSTextureSet;
		private static CoreSLayout coreSLayout;
		private static SmartControllerTextureSet smartControllerTextureSet;
		private static SmartControllerLayout smartControllerLayout;

		[DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		internal static void Draw(ManagedVehicle vehicle)
		{
			EnsureRenderHook();
			UpdateScreenSize();
			EnsurePlacementLoaded();
			if (placementNeedsClamp)
			{
				ClampHudPlacementToScreen();
				placementNeedsClamp = false;
			}
			ProcessHudToggleInput();
			ProcessPlacementInput();
			UpdateEditMenuContext(vehicle);

			bool validVehicle = vehicle != null && vehicle.Vehicle;
			bool placementPreview = IsPositionEditActive();
			if (!hudVisible || IsPauseMenuActive() || (!validVehicle && !placementPreview))
			{
				lock (SyncRoot)
				{
					currentState.Visible = false;
				}
				MarkStateDirty();
				if (vehicle == null || !vehicle.Vehicle)
				{
					lastStateVehicle = null;
				}
				return;
			}

			EnsureTexturesLoaded();

			if (!validVehicle)
			{
				lock (SyncRoot)
				{
					currentState = new HudState { Visible = true };
				}
				lastStateVehicle = null;
				return;
			}

			if (!ReferenceEquals(lastStateVehicle, vehicle))
			{
				lastStateVehicle = vehicle;
				MarkStateDirty();
			}

			if (Interlocked.Exchange(ref stateDirty, 0) == 0)
			{
				RefreshHeadlightState(vehicle);
				return;
			}

			HashSet<string> activeAudio = GetActiveAudioNames(vehicle);
			HashSet<string> activeLights = GetActiveLightNames(vehicle);
			bool hornOn = ContainsAny(activeAudio, HornTokens);
			bool manualOn = IsManualActive(vehicle, activeAudio);
			SirenDisplay sirenDisplay = GetSirenDisplay(activeAudio, vehicle, vehicle.SirenOn, hornOn, manualOn);
			bool controlledHeadlight;
			int headlightIntensity = GetHeadlightIntensity(vehicle, activeLights, out controlledHeadlight);
			bool leftAlleyOn = false;
			bool rightAlleyOn = false;
			bool steadyBurnOn = false;
			bool standbyOn = ContainsAny(activeAudio, StandbyTokens);
			bool blackoutOn = false;
			bool grilleOn = false;
			bool wigWagOn = false;
			bool ext1Audio = ContainsAny(activeAudio, Ext1AudioTokens);
			bool ext2Audio = ContainsAny(activeAudio, Ext2AudioTokens);
			ScanLightFlags(activeLights, ref steadyBurnOn, ref standbyOn, ref blackoutOn, ref grilleOn, ref wigWagOn, ref leftAlleyOn, ref rightAlleyOn);
			standbyOn = standbyOn || IsSirenStandby(vehicle, sirenDisplay, hornOn, manualOn);
			TrafficAdvisorState trafficAdvisor = GetTrafficAdvisorState(activeLights);

			HudState state = new HudState
			{
				Visible = true,
				Siren = sirenDisplay,
				LightStage = GetLightStage(vehicle, activeLights),
				HeadlightIntensity = headlightIntensity,
				TrafficAdvisor = trafficAdvisor,
				HornOn = hornOn,
				ManualOn = manualOn,
				Ext1On = sirenDisplay == SirenDisplay.Ext1 || ext1Audio,
				Ext2On = sirenDisplay == SirenDisplay.Ext2 || ext2Audio,
				TakedownOn = IsTakedownActive(vehicle),
				SteadyBurnOn = steadyBurnOn,
				CruiseOn = ContainsAny(activeLights, CruiseTokens),
				StandbyOn = standbyOn,
				BlackoutOn = blackoutOn,
				GrilleOn = grilleOn,
				WigWagOn = wigWagOn,
				LeftAlleyOn = leftAlleyOn,
				RightAlleyOn = rightAlleyOn,
				CoreRadioOn = ContainsAnyActive(activeLights, activeAudio, CoreRadioTokens),
				CoreHandsFreeOn = ContainsAnyActive(activeLights, activeAudio, CoreHandsFreeTokens),
				CoreSceneRearOn = ContainsAnyActive(activeLights, activeAudio, CoreSceneRearTokens),
				CoreFurryOn = ContainsAnyActive(activeLights, activeAudio, CoreFurryTokens),
				CoreOfficerDownOn = ContainsAnyActive(activeLights, activeAudio, CoreOfficerDownTokens),
				CoreVoiceMessageOn = ContainsAnyActive(activeLights, activeAudio, CoreVoiceMessageTokens),
				CoreArgesOn = ContainsAnyActive(activeLights, activeAudio, CoreArgesTokens),
				CorePinDropOn = ContainsAnyActive(activeLights, activeAudio, CorePinDropTokens),
				CoreFlashOn = ContainsAnyActive(activeLights, activeAudio, CoreFlashTokens),
				CoreDviOn = ContainsAnyActive(activeLights, activeAudio, CoreDviTokens),
				PaOn = ContainsAnyActive(activeLights, activeAudio, PaTokens),
				OverrideOn = ContainsAnyActive(activeLights, activeAudio, OverrideTokens),
				LowPowerOn = ContainsAnyActive(activeLights, activeAudio, LowPowerTokens),
				GunLockOn = ContainsAnyActive(activeLights, activeAudio, GunLockTokens),
				LrcoOn = ContainsAnyActive(activeLights, activeAudio, LrcoTokens),
				WarningOn = ContainsAnyActive(activeLights, activeAudio, WarningTokens),
				DimOn = ContainsAnyActive(activeLights, activeAudio, DimTokens),
				FloodOn = ContainsAnyActive(activeLights, activeAudio, FloodTokens),
				RumblerOn = ContainsAnyActive(activeLights, activeAudio, RumblerTokens),
				TrunkOn = ContainsAnyActive(activeLights, activeAudio, TrunkTokens)
			};

			lock (SyncRoot)
			{
				currentState = state;
			}
			headlightControlledByMode = controlledHeadlight;
		}

		internal static void InvalidateState(ManagedVehicle vehicle)
		{
			if (vehicle == null || ReferenceEquals(vehicle, lastStateVehicle) || ReferenceEquals(vehicle, ManagedVehicle.ActivePlayerVehicle))
			{
				MarkStateDirty();
			}
		}

		private static void MarkStateDirty()
		{
			Interlocked.Exchange(ref stateDirty, 1);
		}

		private static void EnsureRenderHook()
		{
			if (renderHooked)
			{
				return;
			}

			shutdownRequested = false;
			Game.RawFrameRender += OnRawFrameRender;
			GameFiber.StartNew(UpdatePauseStateLoop, "DLS - Legacy HUD Pause Watcher");
			renderHooked = true;
		}

		private static void OnRawFrameRender(object sender, GraphicsEventArgs e)
		{
			Render(e.Graphics);
		}

		private static void UpdatePauseStateLoop()
		{
			while (!shutdownRequested)
			{
				GameFiber.Yield();
				pauseMenuActive = Game.IsPaused || Game.Console.IsOpen || IsNativePauseMenuActive();
			}
		}

		internal static void Shutdown()
		{
			shutdownRequested = true;
			if (renderHooked)
			{
				Game.RawFrameRender -= OnRawFrameRender;
				renderHooked = false;
			}

			lock (SyncRoot)
			{
				currentState.Visible = false;
				textures = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
				animatedTextures = new Dictionary<string, HudAnimation>(StringComparer.OrdinalIgnoreCase);
				textureCaches.Clear();
				sapphireTextureSet = null;
				sapphireLayout = null;
				soundOffTextureSet = null;
				soundOffLayout = null;
				coreSTextureSet = null;
				coreSLayout = null;
				smartControllerTextureSet = null;
				smartControllerLayout = null;
				texturesLoaded = false;
			}
		}
		private static void UpdateScreenSize()
		{
			int now = Environment.TickCount;
			if (lastScreenSizeRefresh != 0 && unchecked(now - lastScreenSizeRefresh) < ScreenSizeRefreshInterval)
			{
				return;
			}
			lastScreenSizeRefresh = now;

			try
			{
				int width = screenWidth;
				int height = screenHeight;
				NativeFunction.Natives.GET_ACTUAL_SCREEN_RESOLUTION(ref width, ref height);
				if (width > 0 && height > 0 && (width != screenWidth || height != screenHeight))
				{
					screenWidth = width;
					screenHeight = height;
					placementNeedsClamp = true;
				}
				else if (width > 0 && height > 0)
				{
					screenWidth = width;
					screenHeight = height;
				}
			}
			catch
			{
			}
		}

		private static void RefreshHeadlightState(ManagedVehicle vehicle)
		{
			if (headlightControlledByMode || vehicle == null || !vehicle.Vehicle)
			{
				return;
			}

			int now = Environment.TickCount;
			if (lastHeadlightRefresh != 0 && unchecked(now - lastHeadlightRefresh) < HeadlightRefreshInterval)
			{
				return;
			}

			int intensity = ReadVehicleHeadlightIntensity(vehicle);
			lastHeadlightRefresh = now;
			cachedNativeHeadlightIntensity = intensity;
			lock (SyncRoot)
			{
				HudState state = currentState;
				state.HeadlightIntensity = intensity;
				currentState = state;
			}
		}
	}
}
