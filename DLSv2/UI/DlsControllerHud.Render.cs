using System;
using System.Collections.Generic;
using Rage;

namespace DLSv2.UI
{
	internal static partial class DlsControllerHud
	{
		private static void Render(Graphics graphics)
		{
			lock (SyncRoot)
			{
				RenderLocked(graphics);
				DrawPlacementCursor(graphics);
			}
		}

		private static void DrawPlacementCursor(Graphics graphics)
		{
			if (!IsPositionEditActive() || IsPauseMenuActive() || placementCursorTexture == null)
			{
				return;
			}

			float mouseX;
			float mouseY;
			GetMousePosition(out mouseX, out mouseY);
			graphics.DrawTexture(placementCursorTexture, new Vector2(mouseX, mouseY), new Vector2(32f, 32f),
				0f, 0f, 1f, 1f, 0f, new Vector2(0f, 0f));
		}

		private static void RenderLocked(Graphics graphics)
		{
			HudState state = currentState;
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

			if (IsCoreSUi())
			{
				DrawCoreSHud(graphics, state, x, y, width, height);
				return;
			}

			if (IsSoundOffUi())
			{
				DrawSoundOffHud(graphics, state, x, y, width, height);
				return;
			}

			if (IsSapphireUi())
			{
				DrawSapphireHud(graphics, state, x, y, width, height);
				return;
			}

			if (textures.ContainsKey(OldDlsBaseKey))
			{
				DrawLayer(graphics, OldDlsBaseKey, x, y, width, height);
			}
			else
			{
				DrawLayer(graphics, "background", x, y, width, height);
			}
			DrawHeadlightIntensityLayers(graphics, state, x, y, width, height);
			DrawSirenLayers(graphics, state, x, y, width, height);
			DrawLightStageLayers(graphics, state, x, y, width, height);
			DrawTrafficAdvisorLayers(graphics, state, x, y, width, height);
			if (state.HornOn) DrawLayer(graphics, "horn_on", x, y, width, height);
			if (state.SteadyBurnOn) DrawLayer(graphics, "sb_on", x, y, width, height);
			if (state.TakedownOn) DrawLayer(graphics, "intlt_on", x, y, width, height);
			if (state.ManualOn) DrawLayer(graphics, "manual_on", x, y, width, height);
			if (state.BlackoutOn) DrawLayer(graphics, "blkt_on", x, y, width, height);
		}

		private static void DrawHeadlightIntensityLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (state.HeadlightIntensity >= 3) DrawLayer(graphics, "hazard_on", x, y, width, height);
			if (state.HeadlightIntensity == 1) DrawLayer(graphics, "lind_on", x, y, width, height);
			if (state.HeadlightIntensity == 2) DrawLayer(graphics, "rind_on", x, y, width, height);
		}

		private static void DrawSirenLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (state.Siren == SirenDisplay.Wail) DrawLayer(graphics, "wail_on", x, y, width, height);
			if (state.Siren == SirenDisplay.Yelp) DrawLayer(graphics, "yelp_on", x, y, width, height);
			if (state.Ext1On) DrawLayer(graphics, "ext1_on", x, y, width, height);
			if (state.Ext2On) DrawLayer(graphics, "ext2_on", x, y, width, height);
		}

		private static void DrawLightStageLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (state.LightStage == 1) DrawLayer(graphics, "s1_on", x, y, width, height);
			if (state.LightStage == 2) DrawLayer(graphics, "s2_on", x, y, width, height);
			if (state.LightStage >= 3) DrawLayer(graphics, "s3_on", x, y, width, height);
		}

		private static void DrawTrafficAdvisorLayers(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (state.TrafficAdvisor == TrafficAdvisorState.Left) DrawLayer(graphics, "taleft_on", x, y, width, height);
			if (state.TrafficAdvisor == TrafficAdvisorState.Split) DrawLayer(graphics, "tadiv_on", x, y, width, height);
			if (state.TrafficAdvisor == TrafficAdvisorState.Right) DrawLayer(graphics, "taright_on", x, y, width, height);
			if (state.TrafficAdvisor == TrafficAdvisorState.Warn) DrawLayer(graphics, "tawarn_on", x, y, width, height);

			bool[] active = GetTrafficAdvisorSegments(state.TrafficAdvisor);
			for (int i = 0; i < TrafficAdvisorSegmentNames.Length; i++)
			{
				if (active[i])
				{
					DrawLayer(graphics, TrafficAdvisorSegmentNames[i] + "_on", x, y, width, height);
				}
			}
		}

		private static bool[] GetTrafficAdvisorSegments(TrafficAdvisorState state)
		{
			bool[] active = trafficAdvisorSegments;
			active[0] = false;
			active[1] = false;
			active[2] = false;
			active[3] = false;
			active[4] = false;
			active[5] = false;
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
				if (flash)
				{
					active[0] = true;
					active[1] = true;
					active[2] = true;
					active[3] = true;
					active[4] = true;
					active[5] = true;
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
			if (sapphireTextureSet == null)
			{
				return;
			}
			EnsureSapphireLayout(x, y, width, height);
			DrawCachedTexture(graphics, sapphireTextureSet.Base, sapphireLayout.Base);

			if (state.LightStage > 0)
			{
				DrawCachedTexture(graphics, sapphireTextureSet.MasterOn, sapphireLayout.Master);
			}
			DrawSapphireTopButtons(graphics, state);
			DrawSapphireSelector(graphics, state);
			DrawSapphireTa(graphics, state);

			if (state.ManualOn)
			{
				DrawCachedTexture(graphics, sapphireTextureSet.ManualOn, sapphireLayout.Manual);
			}
			if (state.HornOn)
			{
				DrawCachedTexture(graphics, sapphireTextureSet.HornOn, sapphireLayout.Horn);
			}
		}

		private static void DrawSoundOffHud(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (soundOffTextureSet == null)
			{
				return;
			}

			EnsureSoundOffLayout(x, y, width, height);
			DrawCachedTexture(graphics, soundOffTextureSet.Base, soundOffLayout.Base);
			DrawSoundOffIndicators(graphics, state);

			Texture switchTexture = soundOffTextureSet.SwitchOff;
			if (state.LightStage == 1)
			{
				switchTexture = soundOffTextureSet.SwitchStage1;
			}
			else if (state.LightStage == 2)
			{
				switchTexture = soundOffTextureSet.SwitchStage2;
			}
			else if (state.LightStage >= 3)
			{
				switchTexture = soundOffTextureSet.SwitchStage3;
			}
			DrawCachedTexture(graphics, switchTexture, soundOffLayout.Switch);

			DrawSoundOffButton(graphics, state.StandbyOn, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Standby);
			DrawSoundOffButton(graphics, state.Siren == SirenDisplay.Yelp, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Yelp);
			DrawSoundOffButton(graphics, state.Siren == SirenDisplay.Wail, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Wail);
			DrawSoundOffButton(graphics, state.Ext1On, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Tone);
			DrawSoundOffButton(graphics, state.Ext2On, soundOffTextureSet.AuxSirenOn, soundOffTextureSet.AuxSirenOff, soundOffLayout.AuxSiren);
			DrawSoundOffButton(graphics, state.TakedownOn, soundOffTextureSet.TakedownOn, soundOffTextureSet.TakedownOff, soundOffLayout.Takedown);
			DrawSoundOffButton(graphics, state.LeftAlleyOn, soundOffTextureSet.LeftAlleyOn, soundOffTextureSet.LeftAlleyOff, soundOffLayout.LeftAlley);
			DrawSoundOffButton(graphics, state.RightAlleyOn, soundOffTextureSet.RightAlleyOn, soundOffTextureSet.RightAlleyOff, soundOffLayout.RightAlley);
			DrawSoundOffButton(graphics, state.CruiseOn, soundOffTextureSet.CruiseOn, soundOffTextureSet.CruiseOff, soundOffLayout.Cruise);
			DrawSoundOffButton(graphics, state.TrafficAdvisor == TrafficAdvisorState.Left, soundOffTextureSet.TaLeftOn, soundOffTextureSet.TaLeftOff, soundOffLayout.TaLeftButton);
			DrawSoundOffButton(graphics, state.TrafficAdvisor == TrafficAdvisorState.Split, soundOffTextureSet.TaSplitOn, soundOffTextureSet.TaSplitOff, soundOffLayout.TaSplitButton);
			DrawSoundOffButton(graphics, state.TrafficAdvisor == TrafficAdvisorState.Right, soundOffTextureSet.TaRightOn, soundOffTextureSet.TaRightOff, soundOffLayout.TaRightButton);
			DrawSoundOffButton(graphics, state.TrafficAdvisor == TrafficAdvisorState.Warn, soundOffTextureSet.TaWarnOn, soundOffTextureSet.TaWarnOff, soundOffLayout.TaWarnButton);
			DrawSoundOffButton(graphics, state.HornOn, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Horn);
			DrawSoundOffButton(graphics, state.ManualOn, soundOffTextureSet.LargeButtonOn, soundOffTextureSet.LargeButtonOff, soundOffLayout.Manual);

			DrawSoundOffTa(graphics, state);
		}

		private static void DrawCoreSHud(Graphics graphics, HudState state, float x, float y, float width, float height)
		{
			if (coreSTextureSet == null)
			{
				return;
			}

			EnsureCoreSLayout(x, y, width, height);
			DrawCachedTexture(graphics, coreSTextureSet.Base, coreSLayout.Base);
			Texture masterTexture = coreSTextureSet.MasterOff;
			System.Drawing.RectangleF masterBounds = coreSLayout.MasterOff;
			if (state.LightStage == 1)
			{
				masterTexture = coreSTextureSet.MasterCode1;
				masterBounds = coreSLayout.MasterCode1;
			}
			else if (state.LightStage == 2)
			{
				masterTexture = coreSTextureSet.MasterCode2;
				masterBounds = coreSLayout.MasterCode2;
			}
			else if (state.LightStage >= 3)
			{
				masterTexture = coreSTextureSet.MasterOn;
				masterBounds = coreSLayout.MasterOn;
			}
			DrawCachedTexture(graphics, masterTexture, masterBounds);

			if (state.StandbyOn) DrawCachedTexture(graphics, coreSTextureSet.StandbyOn, coreSLayout.Standby);
			if (state.CoreRadioOn) DrawCachedTexture(graphics, coreSTextureSet.RadioOn, coreSLayout.Radio);
			if (state.CoreHandsFreeOn) DrawCachedTexture(graphics, coreSTextureSet.HandsFreeOn, coreSLayout.HandsFree);
			if (state.Siren == SirenDisplay.Wail) DrawCachedTexture(graphics, coreSTextureSet.WailOn, coreSLayout.Wail);
			if (state.Siren == SirenDisplay.Yelp) DrawCachedTexture(graphics, coreSTextureSet.YelpOn, coreSLayout.Yelp);
			if (state.Ext1On) DrawCachedTexture(graphics, coreSTextureSet.PiercerOn, coreSLayout.Piercer);
			if (state.ManualOn) DrawCachedTexture(graphics, coreSTextureSet.ManualOn, coreSLayout.Manual);
			if (state.HornOn) DrawCachedTexture(graphics, coreSTextureSet.HornOn, coreSLayout.Horn);
			if (state.LeftAlleyOn) DrawCachedTexture(graphics, coreSTextureSet.LeftAlleyOn, coreSLayout.LeftAlley);
			if (state.TakedownOn) DrawCachedTexture(graphics, coreSTextureSet.TakedownOn, coreSLayout.Takedown);
			if (state.CoreSceneRearOn) DrawCachedTexture(graphics, coreSTextureSet.SceneRearOn, coreSLayout.SceneRear);
			if (state.RightAlleyOn) DrawCachedTexture(graphics, coreSTextureSet.RightAlleyOn, coreSLayout.RightAlley);
			if (state.CoreFurryOn) DrawCachedTexture(graphics, coreSTextureSet.FurryOn, coreSLayout.Furry);
			if (state.CoreOfficerDownOn) DrawCachedTexture(graphics, coreSTextureSet.OfficerDownOn, coreSLayout.OfficerDown);
			if (state.CoreVoiceMessageOn) DrawCachedTexture(graphics, coreSTextureSet.VoiceMessageOn, coreSLayout.VoiceMessage);
			if (state.CoreArgesOn) DrawCachedTexture(graphics, coreSTextureSet.ArgesOn, coreSLayout.Arges);
			if (state.CorePinDropOn) DrawCachedTexture(graphics, coreSTextureSet.PinDropOn, coreSLayout.PinDrop);
			if (state.CruiseOn) DrawCachedTexture(graphics, coreSTextureSet.CruiseOn, coreSLayout.Cruise);
			bool directionalTaOn = state.TrafficAdvisor == TrafficAdvisorState.Left || state.TrafficAdvisor == TrafficAdvisorState.Right;
			if (directionalTaOn) DrawCachedTexture(graphics, coreSTextureSet.TrafficAdvisorOn, coreSLayout.TrafficAdvisor);
			if (state.TrafficAdvisor == TrafficAdvisorState.Warn || state.CoreFlashOn) DrawCachedTexture(graphics, coreSTextureSet.FlashOn, coreSLayout.Flash);
			if (state.TrafficAdvisor == TrafficAdvisorState.Split || state.CoreDviOn) DrawCachedTexture(graphics, coreSTextureSet.DviOn, coreSLayout.Dvi);

			if (state.TrafficAdvisor == TrafficAdvisorState.Left)
			{
				DrawCachedAnimation(graphics, coreSTextureSet.TaLeft, coreSLayout.TaDisplay);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Right)
			{
				DrawCachedAnimation(graphics, coreSTextureSet.TaRight, coreSLayout.TaDisplay);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Split)
			{
				DrawCachedAnimation(graphics, coreSTextureSet.TaSplit, coreSLayout.TaDisplay);
			}
		}

		private static void DrawSoundOffIndicators(Graphics graphics, HudState state)
		{
			if (state.LightStage == 1)
			{
				DrawCachedTexture(graphics, soundOffTextureSet.IndicatorOn, soundOffLayout.Stage1Dot);
			}
			else if (state.LightStage == 2)
			{
				DrawCachedTexture(graphics, soundOffTextureSet.IndicatorOn, soundOffLayout.Stage2Dot);
			}
			else if (state.LightStage >= 3)
			{
				DrawCachedTexture(graphics, soundOffTextureSet.IndicatorOn, soundOffLayout.Stage3Dot);
			}

			bool auxSirenActive = state.Ext2On;
			bool normalSirenActive = state.Siren == SirenDisplay.Wail ||
				state.Siren == SirenDisplay.Yelp || state.Ext1On;
			if (normalSirenActive || auxSirenActive)
			{
				DrawCachedTexture(graphics, soundOffTextureSet.IndicatorOn, soundOffLayout.Speaker1);
			}
			if (auxSirenActive)
			{
				DrawCachedTexture(graphics, soundOffTextureSet.IndicatorOn, soundOffLayout.Speaker2);
			}
		}

		private static void DrawSoundOffButton(Graphics graphics, bool active, Texture onTexture, Texture offTexture, System.Drawing.RectangleF bounds)
		{
			DrawCachedTexture(graphics, active ? onTexture : offTexture, bounds);
		}

		private static void DrawSoundOffTa(Graphics graphics, HudState state)
		{
			if (state.TrafficAdvisor == TrafficAdvisorState.Left)
			{
				DrawCachedAnimation(graphics, soundOffTextureSet.TaLeft, soundOffLayout.TaDisplay);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Right)
			{
				DrawCachedAnimation(graphics, soundOffTextureSet.TaRight, soundOffLayout.TaDisplay);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Split)
			{
				DrawCachedAnimation(graphics, soundOffTextureSet.TaSplit, soundOffLayout.TaDisplay);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Warn)
			{
				DrawCachedAnimation(graphics, soundOffTextureSet.TaWarn, soundOffLayout.TaDisplay);
			}
		}

		private static void DrawSapphireTopButtons(Graphics graphics, HudState state)
		{
			if (state.BlackoutOn) DrawCachedTexture(graphics, sapphireTextureSet.PowerOn, sapphireLayout.Power);
			if (state.GrilleOn) DrawCachedTexture(graphics, sapphireTextureSet.GrilleOn, sapphireLayout.Grille);
			if (state.LeftAlleyOn) DrawCachedTexture(graphics, sapphireTextureSet.LeftAlleyOn, sapphireLayout.LeftAlley);
			if (state.TakedownOn) DrawCachedTexture(graphics, sapphireTextureSet.TakedownOn, sapphireLayout.Takedown);
			if (state.RightAlleyOn) DrawCachedTexture(graphics, sapphireTextureSet.RightAlleyOn, sapphireLayout.RightAlley);
			if (state.LightStage == 1) DrawCachedTexture(graphics, sapphireTextureSet.Mode1On, sapphireLayout.Mode1);
			if (state.LightStage == 2) DrawCachedTexture(graphics, sapphireTextureSet.Mode2On, sapphireLayout.Mode2);
			if (state.LightStage >= 3) DrawCachedTexture(graphics, sapphireTextureSet.Mode3On, sapphireLayout.Mode3);
		}

		private static void DrawSapphireSelector(Graphics graphics, HudState state)
		{
			Texture selector = sapphireTextureSet.SelectHf;
			System.Drawing.RectangleF selectorBounds = sapphireLayout.SelectHf;
			if (state.ManualOn)
			{
				selector = sapphireTextureSet.SelectManual;
				selectorBounds = sapphireLayout.SelectManual;
			}
			else if (state.Siren == SirenDisplay.Wail)
			{
				selector = sapphireTextureSet.SelectT1;
				selectorBounds = sapphireLayout.SelectT1;
			}
			else if (state.Siren == SirenDisplay.Yelp)
			{
				selector = sapphireTextureSet.SelectT2;
				selectorBounds = sapphireLayout.SelectT2;
			}
			else if (state.Siren == SirenDisplay.Ext1 || state.Siren == SirenDisplay.Ext2)
			{
				selector = sapphireTextureSet.SelectT3;
				selectorBounds = sapphireLayout.SelectT3;
			}

			DrawCachedTexture(graphics, selector, selectorBounds);
		}

		private static void DrawSapphireTa(Graphics graphics, HudState state)
		{
			if (state.TrafficAdvisor == TrafficAdvisorState.Left)
			{
				DrawCachedAnimation(graphics, sapphireTextureSet.TaLeft, sapphireLayout.TaDisplay);
				DrawCachedTexture(graphics, sapphireTextureSet.TaLeftOn, sapphireLayout.TaLeftButton);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Right)
			{
				DrawCachedAnimation(graphics, sapphireTextureSet.TaRight, sapphireLayout.TaDisplay);
				DrawCachedTexture(graphics, sapphireTextureSet.TaRightOn, sapphireLayout.TaRightButton);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Split)
			{
				DrawCachedAnimation(graphics, sapphireTextureSet.TaSplit, sapphireLayout.TaDisplay);
				DrawCachedTexture(graphics, sapphireTextureSet.TaLeftOn, sapphireLayout.TaLeftButton);
				DrawCachedTexture(graphics, sapphireTextureSet.TaRightOn, sapphireLayout.TaRightButton);
			}
			else if (state.TrafficAdvisor == TrafficAdvisorState.Warn)
			{
				DrawCachedAnimation(graphics, sapphireTextureSet.TaWarn, sapphireLayout.TaDisplay);
				DrawCachedTexture(graphics, sapphireTextureSet.TaFlashOn, sapphireLayout.TaFlashButton);
			}
		}

		private static void DrawCachedTexture(Graphics graphics, Texture texture, System.Drawing.RectangleF bounds)
		{
			if (texture == null)
			{
				return;
			}
			graphics.DrawTexture(texture, new Vector2(bounds.X, bounds.Y), new Vector2(bounds.Width, bounds.Height), 0f, 0f, 1f, 1f, 0f, new Vector2(0f, 0f));
		}

		private static void DrawCachedAnimation(Graphics graphics, HudAnimation animation, System.Drawing.RectangleF bounds)
		{
			if (animation == null || animation.Frames.Count == 0)
			{
				return;
			}
			DrawCachedTexture(graphics, animation.GetCurrentFrame(Environment.TickCount & int.MaxValue), bounds);
		}

		private static void EnsureSapphireLayout(float x, float y, float width, float height)
		{
			if (sapphireLayout != null && sapphireLayout.Matches(x, y, width, height))
			{
				return;
			}
			float scaleX = width / SapphireTextureWidth;
			float scaleY = height / SapphireTextureHeight;
			sapphireLayout = new SapphireLayout(x, y, width, height, scaleX, scaleY);
		}

		private static void EnsureCoreSLayout(float x, float y, float width, float height)
		{
			if (coreSLayout != null && coreSLayout.Matches(x, y, width, height))
			{
				return;
			}
			float scaleX = width / CoreSTextureWidth;
			float scaleY = height / CoreSTextureHeight;
			coreSLayout = new CoreSLayout(x, y, width, height, scaleX, scaleY);
		}

		private static void EnsureSoundOffLayout(float x, float y, float width, float height)
		{
			if (soundOffLayout != null && soundOffLayout.Matches(x, y, width, height))
			{
				return;
			}
			float scaleX = width / SoundOffTextureWidth;
			float scaleY = height / SoundOffTextureHeight;
			soundOffLayout = new SoundOffLayout(x, y, width, height, scaleX, scaleY);
		}
	}
}
