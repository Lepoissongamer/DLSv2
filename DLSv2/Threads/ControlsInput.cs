using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Threads
{
	// Token: 0x02000028 RID: 40
	internal class ControlsInput
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00007B56 File Offset: 0x00005D56
		public string Name { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00007B5E File Offset: 0x00005D5E
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00007B66 File Offset: 0x00005D66
		public Keys Key { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00007B6F File Offset: 0x00005D6F
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00007B77 File Offset: 0x00005D77
		public Keys KeyModifier { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00007B80 File Offset: 0x00005D80
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00007B88 File Offset: 0x00005D88
		public Keys KeyModifier2 { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00007B91 File Offset: 0x00005D91
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00007B99 File Offset: 0x00005D99
		public ControllerButtons Button { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00007BA2 File Offset: 0x00005DA2
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00007BAA File Offset: 0x00005DAA
		public ControllerButtons ButtonModifier { get; set; }

		// Token: 0x060000D0 RID: 208 RVA: 0x00007BB4 File Offset: 0x00005DB4
		public override string ToString()
		{
			string info = "ControlsInput [" + this.Name + "]: ";
			if (this.KeyModifier != Keys.None)
			{
				info += string.Format("{0} + ", this.KeyModifier);
			}
			if (this.KeyModifier2 != Keys.None)
			{
				info += string.Format("{0} + ", this.KeyModifier2);
			}
			if (this.Key != Keys.None)
			{
				info += string.Format("{0} ", this.Key);
			}
			if (this.Key != Keys.None && this.Button != ControllerButtons.None)
			{
				info += "  /  ";
			}
			if (this.ButtonModifier != ControllerButtons.None)
			{
				info += string.Format("{0} + ", this.ButtonModifier);
			}
			if (this.Button != ControllerButtons.None)
			{
				info += string.Format("{0}", this.Button);
			}
			return info;
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000D1 RID: 209 RVA: 0x00007CA8 File Offset: 0x00005EA8
		// (remove) Token: 0x060000D2 RID: 210 RVA: 0x00007CE0 File Offset: 0x00005EE0
		public event ControlsInput.InputEvent OnInputPressed;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000D3 RID: 211 RVA: 0x00007D18 File Offset: 0x00005F18
		// (remove) Token: 0x060000D4 RID: 212 RVA: 0x00007D50 File Offset: 0x00005F50
		public event ControlsInput.InputEvent OnInputReleased;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000D5 RID: 213 RVA: 0x00007D88 File Offset: 0x00005F88
		// (remove) Token: 0x060000D6 RID: 214 RVA: 0x00007DBC File Offset: 0x00005FBC
		public static event ControlsInput.InputEvent OnAnyInputPressed;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000D7 RID: 215 RVA: 0x00007DF0 File Offset: 0x00005FF0
		// (remove) Token: 0x060000D8 RID: 216 RVA: 0x00007E24 File Offset: 0x00006024
		public static event ControlsInput.InputEvent OnAnyInputReleased;

		// Token: 0x060000D9 RID: 217 RVA: 0x00007E58 File Offset: 0x00006058
		public ControlsInput(string name)
		{
			this.Name = name;
			this.Key = Settings.INI.ReadEnum<Keys>(name, "Key", Keys.None);
			this.KeyModifier = Settings.INI.ReadEnum<Keys>(name, "KeyModifier", Keys.None);
			this.KeyModifier2 = Settings.INI.ReadEnum<Keys>(name, "KeyModifier2", Keys.None);
			this.Button = Settings.INI.ReadEnum<ControllerButtons>(name, "Button", ControllerButtons.None);
			this.ButtonModifier = Settings.INI.ReadEnum<ControllerButtons>(name, "ButtonModifier", ControllerButtons.None);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00007EE8 File Offset: 0x000060E8
		public bool Validate()
		{
			bool obj = this.Key != Keys.None || this.Button > ControllerButtons.None;
			bool areKeyModsValid = ControlsInput.validKeyModifiers.Any((Keys[] k) => k.Contains(this.KeyModifier)) && ControlsInput.validKeyModifiers.Any((Keys[] k) => k.Contains(this.KeyModifier2));
			bool obj2 = obj;
			if (!obj2)
			{
				Log.WriteDlsOnly("Input [" + this.Name + "]: Key or Button must be defined", LogLevel.ERROR);
			}
			if (!areKeyModsValid)
			{
				Log.WriteDlsOnly("Input [" + this.Name + "]: Key modifier must be one of " + string.Join<Keys>(", ", ControlsInput.validKeyModifiers.SelectMany((Keys[] x) => x).ToArray<Keys>()), LogLevel.ERROR);
			}
			return obj2 && areKeyModsValid;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007FB4 File Offset: 0x000061B4
		public void Process()
		{
			bool isHeld = this.IsHeldDown;
			bool isPressed = this.IsJustPressed;
			this.isControllerAvailable = Game.IsControllerConnected;
			if (!ControlsManager.KeysLocked || this.Name == "LOCKALL")
			{
				if (this.wasHeld && !isHeld)
				{
					ControlsInput.InputEvent onInputReleased = this.OnInputReleased;
					if (onInputReleased != null)
					{
						onInputReleased(this, this.Name);
					}
					ControlsInput.InputEvent onAnyInputReleased = ControlsInput.OnAnyInputReleased;
					if (onAnyInputReleased != null)
					{
						onAnyInputReleased(this, this.Name);
					}
				}
				if (isPressed && !this.wasHeld)
				{
					ControlsInput.InputEvent onInputPressed = this.OnInputPressed;
					if (onInputPressed != null)
					{
						onInputPressed(this, this.Name);
					}
					ControlsInput.InputEvent onAnyInputPressed = ControlsInput.OnAnyInputPressed;
					if (onAnyInputPressed != null)
					{
						onAnyInputPressed(this, this.Name);
					}
				}
			}
			this.wasHeld = isHeld;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000806E File Offset: 0x0000626E
		private bool IsKeyPressedNow(Keys key)
		{
			return ControlsManager.PressedKeys.Contains(key);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000807C File Offset: 0x0000627C
		private bool IsKeyAvailable()
		{
			return this.Key != Keys.None && !this.isTextboxOpen && !this.isAnyOtherModifierKeyPressed() && (this.KeyModifier == Keys.None || this.IsKeyPressedNow(this.KeyModifier)) && (this.KeyModifier2 == Keys.None || this.IsKeyPressedNow(this.KeyModifier2));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000080CF File Offset: 0x000062CF
		private bool IsButtonAvailable()
		{
			return this.isControllerAvailable && this.Button != ControllerButtons.None && !this.isAnyOtherModifierButtonPressed() && (this.ButtonModifier == ControllerButtons.None || Game.IsControllerButtonDownRightNow(this.ButtonModifier));
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00008100 File Offset: 0x00006300
		public bool IsJustPressed
		{
			get
			{
				return this.IsKeyJustPressed() || this.IsButtonJustPressed();
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00008112 File Offset: 0x00006312
		private bool IsKeyJustPressed()
		{
			return this.IsKeyAvailable() && this.IsKeyPressedNow(this.Key) && Game.IsKeyDown(this.Key);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00008137 File Offset: 0x00006337
		private bool IsButtonJustPressed()
		{
			return this.IsButtonAvailable() && Game.IsControllerButtonDown(this.Button);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000814E File Offset: 0x0000634E
		public bool IsHeldDown
		{
			get
			{
				return this.IsKeyHeldDown() || this.IsButtonHeldDown();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00008160 File Offset: 0x00006360
		private bool IsKeyHeldDown()
		{
			return this.IsKeyAvailable() && this.IsKeyPressedNow(this.Key);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00008178 File Offset: 0x00006378
		private bool IsButtonHeldDown()
		{
			return this.IsButtonAvailable() && Game.IsControllerButtonDownRightNow(this.Button);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000818F File Offset: 0x0000638F
		private bool isTextboxOpen
		{
			get
			{
				return ControlsManager.IsTextboxOpen;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008198 File Offset: 0x00006398
		private bool isAnyOtherModifierKeyPressed()
		{
			foreach (Keys[] modifiers in ControlsInput.validKeyModifiers)
			{
				foreach (Keys modifier in modifiers)
				{
					if (modifier != Keys.None && !modifiers.Contains(this.KeyModifier) && !modifiers.Contains(this.KeyModifier2) && this.IsKeyPressedNow(modifier))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00008204 File Offset: 0x00006404
		private bool isAnyOtherModifierButtonPressed()
		{
			foreach (ControllerButtons btn in ControlsInput.btnModifiersInUse)
			{
				if (btn != ControllerButtons.None && btn != this.ButtonModifier && btn != this.Button && Game.IsControllerButtonDownRightNow(btn))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008274 File Offset: 0x00006474
		public void RemoveAllSubscribers()
		{
			this.OnInputPressed = null;
			this.OnInputReleased = null;
		}

		// Token: 0x040000AA RID: 170
		private static Keys[][] validKeyModifiers = new Keys[][]
		{
			new Keys[1],
			new Keys[]
			{
				Keys.ShiftKey,
				Keys.LShiftKey,
				Keys.RShiftKey
			},
			new Keys[]
			{
				Keys.ControlKey,
				Keys.LControlKey,
				Keys.RControlKey
			},
			new Keys[]
			{
				Keys.Menu,
				Keys.RMenu,
				Keys.LMenu
			}
		};

		// Token: 0x040000AB RID: 171
		private static List<ControllerButtons> btnModifiersInUse = new List<ControllerButtons>();

		// Token: 0x040000B6 RID: 182
		private bool wasHeld;

		// Token: 0x040000B7 RID: 183
		private bool isControllerAvailable;

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x06000340 RID: 832
		public delegate void InputEvent(ControlsInput sender, string inputName);
	}
}
