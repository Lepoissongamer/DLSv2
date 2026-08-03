using System;
using System.Collections.Generic;
using Rage;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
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
			public List<Texture> TaLeft;
			public List<Texture> TaRight;
			public List<Texture> TaSplit;
			public List<Texture> TaWarn;
			public Texture TaLeftOn;
			public Texture TaRightOn;
			public Texture TaFlashOn;
			public Texture ManualOn;
			public Texture HornOn;
		}

		private sealed class SoundOffTextureSet
		{
			public Texture Base;
			public Texture LargeButtonOn;
			public Texture AuxSirenOn;
			public Texture CruiseOn;
			public Texture TakedownOn;
			public Texture LeftAlleyOn;
			public Texture RightAlleyOn;
			public Texture TaLeftOn;
			public Texture TaSplitOn;
			public Texture TaRightOn;
			public Texture TaWarnOn;
			public Texture SwitchStage1;
			public Texture SwitchStage2;
			public Texture SwitchStage3;
			public List<Texture> TaLeft;
			public List<Texture> TaRight;
			public List<Texture> TaSplit;
			public List<Texture> TaWarn;
		}

		private sealed class HudTextureCache
		{
			public readonly Dictionary<string, Texture> Textures;
			public readonly Dictionary<string, List<Texture>> AnimatedTextures;
			public readonly SapphireTextureSet SapphireTextures;
			public readonly SoundOffTextureSet SoundOffTextures;

			public HudTextureCache(Dictionary<string, Texture> textures, Dictionary<string, List<Texture>> animatedTextures, SapphireTextureSet sapphireTextures, SoundOffTextureSet soundOffTextures)
			{
				Textures = textures;
				AnimatedTextures = animatedTextures;
				SapphireTextures = sapphireTextures;
				SoundOffTextures = soundOffTextures;
			}
		}

		private sealed class SoundOffLayout
		{
			private readonly float x;
			private readonly float y;
			private readonly float width;
			private readonly float height;
			public readonly System.Drawing.RectangleF Base;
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
				Standby = CreateRectangle(x, y, scaleX, scaleY, 112f, 107f, 144f, 93f);
				Yelp = CreateRectangle(x, y, scaleX, scaleY, 296f, 107f, 144f, 93f);
				Wail = CreateRectangle(x, y, scaleX, scaleY, 112f, 288f, 144f, 93f);
				Tone = CreateRectangle(x, y, scaleX, scaleY, 296f, 288f, 144f, 93f);
				Takedown = CreateRectangle(x, y, scaleX, scaleY, 624f, 189f, 128f, 83f);
				LeftAlley = CreateRectangle(x, y, scaleX, scaleY, 784f, 189f, 128f, 83f);
				RightAlley = CreateRectangle(x, y, scaleX, scaleY, 944f, 189f, 128f, 83f);
				Cruise = CreateRectangle(x, y, scaleX, scaleY, 1104f, 189f, 128f, 83f);
				TaLeftButton = CreateRectangle(x, y, scaleX, scaleY, 624f, 333f, 128f, 84f);
				TaSplitButton = CreateRectangle(x, y, scaleX, scaleY, 784f, 333f, 128f, 84f);
				TaRightButton = CreateRectangle(x, y, scaleX, scaleY, 944f, 333f, 128f, 84f);
				TaWarnButton = CreateRectangle(x, y, scaleX, scaleY, 1104f, 333f, 128f, 84f);
				TaDisplay = CreateRectangle(x, y, scaleX, scaleY, 674f, 10f, 500f, 160f);
				Switch = CreateRectangle(x, y, scaleX, scaleY, 187f, 534f, 240f, 78f);
				AuxSiren = CreateRectangle(x, y, scaleX, scaleY, 567f, 491f, 72f, 69f);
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
