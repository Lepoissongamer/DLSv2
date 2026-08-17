using System;
using System.Collections.Generic;
using Rage;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private sealed class HudAnimation
		{
			private const int DefaultFrameDuration = 120;
			private readonly int[] frameDurations;
			private readonly int totalDuration;
			public readonly List<Texture> Frames;

			public HudAnimation(List<Texture> frames, int[] durations)
			{
				Frames = frames ?? new List<Texture>();
				frameDurations = new int[Frames.Count];
				for (int i = 0; i < frameDurations.Length; i++)
				{
					int duration = durations != null && i < durations.Length ? durations[i] : DefaultFrameDuration;
					frameDurations[i] = duration > 0 ? duration : DefaultFrameDuration;
					totalDuration += frameDurations[i];
				}
			}

			public Texture GetCurrentFrame(int elapsedMilliseconds)
			{
				if (Frames.Count == 0 || totalDuration <= 0)
				{
					return null;
				}

				int animationTime = elapsedMilliseconds % totalDuration;
				for (int i = 0; i < frameDurations.Length; i++)
				{
					if (animationTime < frameDurations[i])
					{
						return Frames[i];
					}
					animationTime -= frameDurations[i];
				}

				return Frames[Frames.Count - 1];
			}
		}

		private sealed class SapphireTextureSet
		{
			public Texture Base;
			public Texture MasterOff;
			public Texture Master1;
			public Texture Master2;
			public Texture Master3;
			public Texture LeftAlleyOn;
			public Texture TakedownOn;
			public Texture RightAlleyOn;
			public Texture OverrideOn;
			public Texture Aux1On;
			public Texture Aux2On;
			public Texture LowPowerOn;
			public Texture GunLockOn;
			public Texture DialRadio;
			public Texture DialPa;
			public Texture DialManual;
			public Texture DialHandsFree;
			public Texture DialT1;
			public Texture DialT2;
			public Texture DialT3;
			public HudAnimation TaLeft;
			public HudAnimation TaRight;
			public HudAnimation TaSplit;
			public Texture TaLeftOn;
			public Texture TaRightOn;
			public Texture TaFlashOn;
			public Texture ManualOn;
			public Texture HornOn;
		}

		private sealed class SmartControllerTextureSet
		{
			public Texture Base;
			public Texture SwitchOff;
			public Texture SwitchStage1;
			public Texture SwitchStage2;
			public Texture SwitchStage3;
			public Texture LrcoOn;
			public Texture WarnOn;
			public Texture DimOn;
			public Texture FloodOn;
			public Texture StandbyOn;
			public Texture RadioOn;
			public Texture PaOn;
			public Texture WailOn;
			public Texture YelpOn;
			public Texture ManualOn;
			public Texture HornOn;
			public Texture RumblerOn;
			public Texture LeftAlleyOn;
			public Texture TakedownOn;
			public Texture RightAlleyOn;
			public Texture TrunkOn;
			public Texture GunLockOn;
			public HudAnimation TaLeft;
			public HudAnimation TaRight;
			public HudAnimation TaSplit;
			public HudAnimation TaWarn;
		}

		private sealed class SoundOffTextureSet
		{
			public Texture Base;
			public Texture IndicatorOn;
			public Texture LargeButtonOff;
			public Texture LargeButtonOn;
			public Texture AuxSirenOff;
			public Texture AuxSirenOn;
			public Texture CruiseOff;
			public Texture CruiseOn;
			public Texture TakedownOff;
			public Texture TakedownOn;
			public Texture LeftAlleyOff;
			public Texture LeftAlleyOn;
			public Texture RightAlleyOff;
			public Texture RightAlleyOn;
			public Texture TaLeftOff;
			public Texture TaLeftOn;
			public Texture TaSplitOff;
			public Texture TaSplitOn;
			public Texture TaRightOff;
			public Texture TaRightOn;
			public Texture TaWarnOff;
			public Texture TaWarnOn;
			public Texture SwitchOff;
			public Texture SwitchStage1;
			public Texture SwitchStage2;
			public Texture SwitchStage3;
			public HudAnimation TaLeft;
			public HudAnimation TaRight;
			public HudAnimation TaSplit;
			public HudAnimation TaWarn;
		}

		private sealed class CoreSTextureSet
		{
			public Texture Base;
			public Texture MasterOff;
			public Texture MasterCode1;
			public Texture MasterCode2;
			public Texture MasterOn;
			public Texture StandbyOn;
			public Texture RadioOn;
			public Texture HandsFreeOn;
			public Texture WailOn;
			public Texture YelpOn;
			public Texture PiercerOn;
			public Texture ManualOn;
			public Texture HornOn;
			public Texture LeftAlleyOn;
			public Texture TakedownOn;
			public Texture SceneRearOn;
			public Texture RightAlleyOn;
			public Texture FurryOn;
			public Texture OfficerDownOn;
			public Texture VoiceMessageOn;
			public Texture ArgesOn;
			public Texture PinDropOn;
			public Texture CruiseOn;
			public Texture TrafficAdvisorOn;
			public Texture FlashOn;
			public Texture DviOn;
			public HudAnimation TaLeft;
			public HudAnimation TaRight;
			public HudAnimation TaSplit;
		}

		private sealed class HudTextureCache
		{
			public readonly Dictionary<string, Texture> Textures;
			public readonly Dictionary<string, HudAnimation> AnimatedTextures;
			public readonly SapphireTextureSet SapphireTextures;
			public readonly SoundOffTextureSet SoundOffTextures;
			public readonly CoreSTextureSet CoreSTextures;
			public readonly SmartControllerTextureSet SmartControllerTextures;

			public HudTextureCache(Dictionary<string, Texture> textures, Dictionary<string, HudAnimation> animatedTextures, SapphireTextureSet sapphireTextures, SoundOffTextureSet soundOffTextures, CoreSTextureSet coreSTextures, SmartControllerTextureSet smartControllerTextures)
			{
				Textures = textures;
				AnimatedTextures = animatedTextures;
				SapphireTextures = sapphireTextures;
				SoundOffTextures = soundOffTextures;
				CoreSTextures = coreSTextures;
				SmartControllerTextures = smartControllerTextures;
			}
		}

		private sealed class SoundOffLayout
		{
			private readonly float x;
			private readonly float y;
			private readonly float width;
			private readonly float height;
			public readonly System.Drawing.RectangleF Base;
			public readonly System.Drawing.RectangleF Speaker1;
			public readonly System.Drawing.RectangleF Speaker2;
			public readonly System.Drawing.RectangleF Standby;
			public readonly System.Drawing.RectangleF Yelp;
			public readonly System.Drawing.RectangleF Wail;
			public readonly System.Drawing.RectangleF Tone;
			public readonly System.Drawing.RectangleF Takedown;
			public readonly System.Drawing.RectangleF LeftAlley;
			public readonly System.Drawing.RectangleF RightAlley;
			public readonly System.Drawing.RectangleF Cruise;
			public readonly System.Drawing.RectangleF TaLeftButton;
			public readonly System.Drawing.RectangleF TaSplitButton;
			public readonly System.Drawing.RectangleF TaRightButton;
			public readonly System.Drawing.RectangleF TaWarnButton;
			public readonly System.Drawing.RectangleF TaDisplay;
			public readonly System.Drawing.RectangleF Switch;
			public readonly System.Drawing.RectangleF Stage1Dot;
			public readonly System.Drawing.RectangleF Stage2Dot;
			public readonly System.Drawing.RectangleF Stage3Dot;
			public readonly System.Drawing.RectangleF AuxSiren;
			public readonly System.Drawing.RectangleF Horn;
			public readonly System.Drawing.RectangleF Manual;

			public SoundOffLayout(float x, float y, float width, float height, float scaleX, float scaleY)
			{
				this.x = x;
				this.y = y;
				this.width = width;
				this.height = height;
				Base = new System.Drawing.RectangleF(x, y, width, height);
				Speaker1 = CreateRectangle(x, y, scaleX, scaleY, 508f, 61f, 39f, 39f);
				Speaker2 = CreateRectangle(x, y, scaleX, scaleY, 508f, 160f, 39f, 39f);
				Standby = CreateRectangle(x, y, scaleX, scaleY, 112f, 107f, 144f, 93f);
				Yelp = CreateRectangle(x, y, scaleX, scaleY, 286f, 106f, 154f, 94f);
				Wail = CreateRectangle(x, y, scaleX, scaleY, 112f, 288f, 144f, 93f);
				Tone = CreateRectangle(x, y, scaleX, scaleY, 286f, 287f, 154f, 94f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 624f, 189f, 128f, 83f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 784f, 189f, 128f, 83f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 944f, 189f, 128f, 83f);
				Cruise = CreateRectangle(x, y, scaleX, scaleY, 1104f, 189f, 128f, 83f);
				TaLeftButton = CreateRectangle(x, y, scaleX, scaleY, 624f, 333f, 128f, 84f);
				TaSplitButton = CreateRectangle(x, y, scaleX, scaleY, 784f, 333f, 128f, 84f);
				TaRightButton = CreateRectangle(x, y, scaleX, scaleY, 944f, 333f, 128f, 84f);
				TaWarnButton = CreateRectangle(x, y, scaleX, scaleY, 1104f, 333f, 128f, 84f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 674f, 10f, 500f, 160f);
				Switch = CreateRectangle(x, y, scaleX, scaleY, 167f, 527f, 278f, 91f);
				Stage1Dot = CreateRectangle(x, y, scaleX, scaleY, 189f, 456f, 39f, 39f);
				Stage2Dot = CreateRectangle(x, y, scaleX, scaleY, 285f, 456f, 39f, 39f);
				Stage3Dot = CreateRectangle(x, y, scaleX, scaleY, 381f, 456f, 39f, 39f);
				AuxSiren = CreateRectangle(x, y, scaleX, scaleY, 568f, 490f, 72f, 69f);
				Horn = CreateRectangle(x, y, scaleX, scaleY, 745f, 494f, 144f, 93f);
				Manual = CreateRectangle(x, y, scaleX, scaleY, 963f, 494f, 144f, 93f);
			}

			public bool Matches(float candidateX, float candidateY, float candidateWidth, float candidateHeight)
			{
				return x == candidateX && y == candidateY && width == candidateWidth && height == candidateHeight;
			}

			private static System.Drawing.RectangleF CreateRectangle(float x, float y, float scaleX, float scaleY, float layerX, float layerY, float layerWidth, float layerHeight)
			{
				return new System.Drawing.RectangleF(x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
			}
		}

		private sealed class CoreSLayout
		{
			private readonly float x;
			private readonly float y;
			private readonly float width;
			private readonly float height;
			public readonly System.Drawing.RectangleF Base;
			public readonly System.Drawing.RectangleF MasterOff;
			public readonly System.Drawing.RectangleF MasterCode1;
			public readonly System.Drawing.RectangleF MasterCode2;
			public readonly System.Drawing.RectangleF MasterOn;
			public readonly System.Drawing.RectangleF Standby;
			public readonly System.Drawing.RectangleF Radio;
			public readonly System.Drawing.RectangleF HandsFree;
			public readonly System.Drawing.RectangleF Wail;
			public readonly System.Drawing.RectangleF Yelp;
			public readonly System.Drawing.RectangleF Piercer;
			public readonly System.Drawing.RectangleF Manual;
			public readonly System.Drawing.RectangleF Horn;
			public readonly System.Drawing.RectangleF LeftAlley;
			public readonly System.Drawing.RectangleF Takedown;
			public readonly System.Drawing.RectangleF SceneRear;
			public readonly System.Drawing.RectangleF RightAlley;
			public readonly System.Drawing.RectangleF Furry;
			public readonly System.Drawing.RectangleF OfficerDown;
			public readonly System.Drawing.RectangleF VoiceMessage;
			public readonly System.Drawing.RectangleF Arges;
			public readonly System.Drawing.RectangleF PinDrop;
			public readonly System.Drawing.RectangleF Cruise;
			public readonly System.Drawing.RectangleF TrafficAdvisor;
			public readonly System.Drawing.RectangleF Flash;
			public readonly System.Drawing.RectangleF Dvi;
			public readonly System.Drawing.RectangleF TaDisplay;

			public CoreSLayout(float x, float y, float width, float height, float scaleX, float scaleY)
			{
				this.x = x;
				this.y = y;
				this.width = width;
				this.height = height;
				Base = new System.Drawing.RectangleF(x, y, width, height);
				MasterOff = CreateRectangle(x, y, scaleX, scaleY, 56f, 386f, 308f, 182f);
				MasterCode1 = CreateRectangle(x, y, scaleX, scaleY, 56f, 386f, 344f, 182f);
				MasterCode2 = CreateRectangle(x, y, scaleX, scaleY, 56f, 386f, 344f, 182f);
				MasterOn = CreateRectangle(x, y, scaleX, scaleY, 132f, 384f, 306f, 184f);
				Standby = CreateRectangle(x, y, scaleX, scaleY, 68f, 64f, 156f, 132f);
				Radio = CreateRectangle(x, y, scaleX, scaleY, 247f, 64f, 156f, 132f);
				HandsFree = CreateRectangle(x, y, scaleX, scaleY, 425f, 64f, 156f, 132f);
				Wail = CreateRectangle(x, y, scaleX, scaleY, 604f, 64f, 156f, 132f);
				Yelp = CreateRectangle(x, y, scaleX, scaleY, 782f, 64f, 156f, 132f);
				Piercer = CreateRectangle(x, y, scaleX, scaleY, 961f, 64f, 156f, 132f);
				Manual = CreateRectangle(x, y, scaleX, scaleY, 1139f, 64f, 156f, 132f);
				Horn = CreateRectangle(x, y, scaleX, scaleY, 1317f, 64f, 156f, 132f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 610f, 260f, 150f, 126f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 787f, 260f, 150f, 126f);
				SceneRear = CreateRectangle(x, y, scaleX, scaleY, 964f, 260f, 150f, 126f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 1141f, 260f, 150f, 126f);
				Furry = CreateRectangle(x, y, scaleX, scaleY, 1317f, 260f, 150f, 126f);
				OfficerDown = CreateRectangle(x, y, scaleX, scaleY, 611f, 425f, 150f, 126f);
				VoiceMessage = CreateRectangle(x, y, scaleX, scaleY, 788f, 425f, 150f, 126f);
				Arges = CreateRectangle(x, y, scaleX, scaleY, 965f, 425f, 150f, 126f);
				PinDrop = CreateRectangle(x, y, scaleX, scaleY, 1142f, 425f, 150f, 126f);
				Cruise = CreateRectangle(x, y, scaleX, scaleY, 1318f, 425f, 150f, 126f);
				TrafficAdvisor = CreateRectangle(x, y, scaleX, scaleY, 636f, 604f, 231f, 134f);
				Flash = CreateRectangle(x, y, scaleX, scaleY, 928f, 604f, 231f, 134f);
				Dvi = CreateRectangle(x, y, scaleX, scaleY, 1222f, 604f, 231f, 134f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 78f, 658f, 512f, 42f);
			}

			public bool Matches(float candidateX, float candidateY, float candidateWidth, float candidateHeight)
			{
				return x == candidateX && y == candidateY && width == candidateWidth && height == candidateHeight;
			}

			private static System.Drawing.RectangleF CreateRectangle(float x, float y, float scaleX, float scaleY, float layerX, float layerY, float layerWidth, float layerHeight)
			{
				return new System.Drawing.RectangleF(x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
			}
		}

		private sealed class SapphireLayout
		{
			private readonly float x;
			private readonly float y;
			private readonly float width;
			private readonly float height;
			public readonly System.Drawing.RectangleF Base;
			public readonly System.Drawing.RectangleF Master;
			public readonly System.Drawing.RectangleF LeftAlley;
			public readonly System.Drawing.RectangleF Takedown;
			public readonly System.Drawing.RectangleF RightAlley;
			public readonly System.Drawing.RectangleF Override;
			public readonly System.Drawing.RectangleF Aux1;
			public readonly System.Drawing.RectangleF Aux2;
			public readonly System.Drawing.RectangleF LowPower;
			public readonly System.Drawing.RectangleF GunLock;
			public readonly System.Drawing.RectangleF SirenDial;
			public readonly System.Drawing.RectangleF TaDisplay;
			public readonly System.Drawing.RectangleF TaLeftButton;
			public readonly System.Drawing.RectangleF TaRightButton;
			public readonly System.Drawing.RectangleF TaFlashButton;
			public readonly System.Drawing.RectangleF Manual;
			public readonly System.Drawing.RectangleF Horn;

			public SapphireLayout(float x, float y, float width, float height, float scaleX, float scaleY)
			{
				this.x = x;
				this.y = y;
				this.width = width;
				this.height = height;
				Base = new System.Drawing.RectangleF(x, y, width, height);
				Master = CreateRectangle(x, y, scaleX, scaleY, 66f, 264f, 223f, 116f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 60f, 46f, 98f, 82f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 177f, 46f, 98f, 82f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 294f, 46f, 98f, 82f);
				Override = CreateRectangle(x, y, scaleX, scaleY, 410f, 46f, 98f, 82f);
				Aux1 = CreateRectangle(x, y, scaleX, scaleY, 525f, 46f, 98f, 82f);
				Aux2 = CreateRectangle(x, y, scaleX, scaleY, 639f, 46f, 98f, 82f);
				LowPower = CreateRectangle(x, y, scaleX, scaleY, 755f, 46f, 98f, 82f);
				GunLock = CreateRectangle(x, y, scaleX, scaleY, 871f, 46f, 98f, 82f);
				SirenDial = CreateRectangle(x, y, scaleX, scaleY, 410f, 200f, 163f, 162f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 68f, 442f, 327f, 24f);
				TaLeftButton = CreateRectangle(x, y, scaleX, scaleY, 429f, 413f, 147f, 81f);
				TaRightButton = CreateRectangle(x, y, scaleX, scaleY, 614f, 413f, 147f, 81f);
				TaFlashButton = CreateRectangle(x, y, scaleX, scaleY, 805f, 412f, 145f, 80f);
				Manual = CreateRectangle(x, y, scaleX, scaleY, 663f, 175f, 182f, 83f);
				Horn = CreateRectangle(x, y, scaleX, scaleY, 663f, 284f, 182f, 83f);
			}

			public bool Matches(float candidateX, float candidateY, float candidateWidth, float candidateHeight)
			{
				return x == candidateX && y == candidateY && width == candidateWidth && height == candidateHeight;
			}

			private static System.Drawing.RectangleF CreateRectangle(float x, float y, float scaleX, float scaleY, float layerX, float layerY, float layerWidth, float layerHeight)
			{
				return new System.Drawing.RectangleF(x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
			}
		}

		private sealed class SmartControllerLayout
		{
			private readonly float x;
			private readonly float y;
			private readonly float width;
			private readonly float height;
			public readonly System.Drawing.RectangleF Base;
			public readonly System.Drawing.RectangleF Switch;
			public readonly System.Drawing.RectangleF Lrco;
			public readonly System.Drawing.RectangleF Warn;
			public readonly System.Drawing.RectangleF Dim;
			public readonly System.Drawing.RectangleF Flood;
			public readonly System.Drawing.RectangleF Standby;
			public readonly System.Drawing.RectangleF Radio;
			public readonly System.Drawing.RectangleF Pa;
			public readonly System.Drawing.RectangleF Wail;
			public readonly System.Drawing.RectangleF Yelp;
			public readonly System.Drawing.RectangleF Manual;
			public readonly System.Drawing.RectangleF Horn;
			public readonly System.Drawing.RectangleF Rumbler;
			public readonly System.Drawing.RectangleF LeftAlley;
			public readonly System.Drawing.RectangleF Takedown;
			public readonly System.Drawing.RectangleF RightAlley;
			public readonly System.Drawing.RectangleF Trunk;
			public readonly System.Drawing.RectangleF GunLock;
			public readonly System.Drawing.RectangleF TaDisplay;

			public SmartControllerLayout(float x, float y, float width, float height, float scaleX, float scaleY)
			{
				this.x = x;
				this.y = y;
				this.width = width;
				this.height = height;
				Base = new System.Drawing.RectangleF(x, y, width, height);
				Switch = CreateRectangle(x, y, scaleX, scaleY, 114f, 405f, 368f, 119f);
				Lrco = CreateRectangle(x, y, scaleX, scaleY, 72f, 97f, 112f, 110f);
				Warn = CreateRectangle(x, y, scaleX, scaleY, 216f, 97f, 120f, 110f);
				Dim = CreateRectangle(x, y, scaleX, scaleY, 952f, 95f, 120f, 114f);
				Flood = CreateRectangle(x, y, scaleX, scaleY, 1096f, 94f, 120f, 113f);
				Standby = CreateRectangle(x, y, scaleX, scaleY, 72f, 257f, 120f, 114f);
				Radio = CreateRectangle(x, y, scaleX, scaleY, 216f, 257f, 120f, 114f);
				Pa = CreateRectangle(x, y, scaleX, scaleY, 360f, 257f, 120f, 114f);
				Wail = CreateRectangle(x, y, scaleX, scaleY, 512f, 257f, 120f, 114f);
				Yelp = CreateRectangle(x, y, scaleX, scaleY, 656f, 257f, 120f, 114f);
				Manual = CreateRectangle(x, y, scaleX, scaleY, 801f, 257f, 120f, 114f);
				Horn = CreateRectangle(x, y, scaleX, scaleY, 952f, 256f, 120f, 115f);
				Rumbler = CreateRectangle(x, y, scaleX, scaleY, 1096f, 257f, 120f, 114f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 512f, 418f, 120f, 114f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 656f, 418f, 120f, 114f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 801f, 418f, 120f, 114f);
				Trunk = CreateRectangle(x, y, scaleX, scaleY, 952f, 418f, 120f, 114f);
				GunLock = CreateRectangle(x, y, scaleX, scaleY, 1096f, 418f, 120f, 114f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 432f, 162f, 424f, 12f);
			}

			public bool Matches(float candidateX, float candidateY, float candidateWidth, float candidateHeight)
			{
				return x == candidateX && y == candidateY && width == candidateWidth && height == candidateHeight;
			}

			private static System.Drawing.RectangleF CreateRectangle(float x, float y, float scaleX, float scaleY, float layerX, float layerY, float layerWidth, float layerHeight)
			{
				return new System.Drawing.RectangleF(x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
			}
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
			public bool CruiseOn;
			public bool StandbyOn;
			public bool BlackoutOn;
			public bool GrilleOn;
			public bool WigWagOn;
			public bool LeftAlleyOn;
			public bool RightAlleyOn;
			public bool CoreRadioOn;
			public bool CoreHandsFreeOn;
			public bool CoreSceneRearOn;
			public bool CoreFurryOn;
			public bool CoreOfficerDownOn;
			public bool CoreVoiceMessageOn;
			public bool CoreArgesOn;
			public bool CorePinDropOn;
			public bool CoreFlashOn;
			public bool CoreDviOn;
			public bool PaOn;
			public bool OverrideOn;
			public bool LowPowerOn;
			public bool GunLockOn;
			public bool LrcoOn;
			public bool WarningOn;
			public bool DimOn;
			public bool FloodOn;
			public bool RumblerOn;
			public bool TrunkOn;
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
