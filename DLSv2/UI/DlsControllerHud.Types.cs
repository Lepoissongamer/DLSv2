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
			public Texture MasterOn;
			public Texture PowerOn;
			public Texture GrilleOn;
			public Texture LeftAlleyOn;
			public Texture TakedownOn;
			public Texture RightAlleyOn;
			public Texture Mode1On;
			public Texture Mode2On;
			public Texture Mode3On;
			public Texture SelectHf;
			public Texture SelectManual;
			public Texture SelectT1;
			public Texture SelectT2;
			public Texture SelectT3;
			public HudAnimation TaLeft;
			public HudAnimation TaRight;
			public HudAnimation TaSplit;
			public HudAnimation TaWarn;
			public Texture TaLeftOn;
			public Texture TaRightOn;
			public Texture TaFlashOn;
			public Texture ManualOn;
			public Texture HornOn;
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

			public HudTextureCache(Dictionary<string, Texture> textures, Dictionary<string, HudAnimation> animatedTextures, SapphireTextureSet sapphireTextures, SoundOffTextureSet soundOffTextures, CoreSTextureSet coreSTextures)
			{
				Textures = textures;
				AnimatedTextures = animatedTextures;
				SapphireTextures = sapphireTextures;
				SoundOffTextures = soundOffTextures;
				CoreSTextures = coreSTextures;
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
			public readonly System.Drawing.RectangleF Power;
			public readonly System.Drawing.RectangleF Grille;
			public readonly System.Drawing.RectangleF LeftAlley;
			public readonly System.Drawing.RectangleF Takedown;
			public readonly System.Drawing.RectangleF RightAlley;
			public readonly System.Drawing.RectangleF Mode1;
			public readonly System.Drawing.RectangleF Mode2;
			public readonly System.Drawing.RectangleF Mode3;
			public readonly System.Drawing.RectangleF SelectHf;
			public readonly System.Drawing.RectangleF SelectManual;
			public readonly System.Drawing.RectangleF SelectT1;
			public readonly System.Drawing.RectangleF SelectT2;
			public readonly System.Drawing.RectangleF SelectT3;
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
				Master = CreateRectangle(x, y, scaleX, scaleY, 64f, 220f, 297f, 242f);
				Power = CreateRectangle(x, y, scaleX, scaleY, 88f, 91f, 116f, 88f);
				Grille = CreateRectangle(x, y, scaleX, scaleY, 214f, 91f, 116f, 88f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 340f, 91f, 116f, 88f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 466f, 91f, 116f, 88f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 592f, 91f, 116f, 88f);
				Mode1 = CreateRectangle(x, y, scaleX, scaleY, 718f, 91f, 116f, 88f);
				Mode2 = CreateRectangle(x, y, scaleX, scaleY, 844f, 91f, 116f, 88f);
				Mode3 = CreateRectangle(x, y, scaleX, scaleY, 970f, 91f, 116f, 88f);
				SelectHf = CreateCenteredRectangle(x, y, scaleX, scaleY, 557f, 337f, 181f, 175f);
				SelectManual = CreateCenteredRectangle(x, y, scaleX, scaleY, 557f, 337f, 169f, 189f);
				SelectT1 = CreateCenteredRectangle(x, y, scaleX, scaleY, 557f, 337f, 174f, 174f);
				SelectT2 = CreateCenteredRectangle(x, y, scaleX, scaleY, 557f, 337f, 182f, 174f);
				SelectT3 = CreateCenteredRectangle(x, y, scaleX, scaleY, 557f, 337f, 174f, 180f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 76f, 494f, 401f, 88f);
				TaLeftButton = CreateRectangle(x, y, scaleX, scaleY, 502f, 496f, 165f, 86f);
				TaRightButton = CreateRectangle(x, y, scaleX, scaleY, 704f, 496f, 165f, 86f);
				TaFlashButton = CreateRectangle(x, y, scaleX, scaleY, 906f, 496f, 165f, 86f);
				Manual = CreateRectangle(x, y, scaleX, scaleY, 742f, 224f, 222f, 105f);
				Horn = CreateRectangle(x, y, scaleX, scaleY, 742f, 337f, 222f, 105f);
			}

			public bool Matches(float candidateX, float candidateY, float candidateWidth, float candidateHeight)
			{
				return x == candidateX && y == candidateY && width == candidateWidth && height == candidateHeight;
			}

			private static System.Drawing.RectangleF CreateRectangle(float x, float y, float scaleX, float scaleY, float layerX, float layerY, float layerWidth, float layerHeight)
			{
				return new System.Drawing.RectangleF(x + layerX * scaleX, y + layerY * scaleY, layerWidth * scaleX, layerHeight * scaleY);
			}

			private static System.Drawing.RectangleF CreateCenteredRectangle(float x, float y, float scaleX, float scaleY, float centerX, float centerY, float sourceWidth, float sourceHeight)
			{
				float scaledWidth = sourceWidth * scaleX;
				float scaledHeight = sourceHeight * scaleY;
				return new System.Drawing.RectangleF(x + centerX * scaleX - scaledWidth / 2f, y + centerY * scaleY - scaledHeight / 2f, scaledWidth, scaledHeight);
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
