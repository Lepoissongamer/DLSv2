using System;
using System.Collections.Generic;
using System.Linq;
using DLSv2.Threads;
using DLSv2.UI;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Core
{
	// Token: 0x02000043 RID: 67
	public class ManagedVehicle
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00009614 File Offset: 0x00007814
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000961B File Offset: 0x0000781B
		public static ManagedVehicle ActivePlayerVehicle { get; set; }

		// Token: 0x06000149 RID: 329 RVA: 0x00009624 File Offset: 0x00007824
		public ManagedVehicle(Vehicle vehicle)
		{
			if (!vehicle)
			{
				return;
			}
			this.Vehicle = vehicle;
			this.VehicleHandle = vehicle.Handle;
			this.sirenInstance = new SirenInstance(vehicle);
			("Detected DLS vehicle " + this.VehicleHandle.ToString("X")).ToLog(LogLevel.DEBUG);
			DLSModel _dlsModel;
			Entrypoint.DLSModels.TryGetValue(vehicle.Model, out _dlsModel);
			if (_dlsModel == null)
			{
				return;
			}
			this.dlsModel = _dlsModel;
			foreach (LightControlGroup cG in this.dlsModel.ControlGroups)
			{
				this.LightControlGroups.Add(cG.Name, new LightControlGroupInstance(cG));
			}
			foreach (LightMode mode3 in this.dlsModel.Modes)
			{
				this.LightModes.Add(mode3.Name, new LightModeInstance(mode3));
			}
			foreach (AudioControlGroup cG2 in this.dlsModel.AudioSettings.AudioControlGroups)
			{
				this.AudioControlGroups.Add(cG2.Name, new AudioControlGroupInstance(cG2));
			}
			foreach (AudioMode mode2 in this.dlsModel.AudioSettings.AudioModes)
			{
				this.AudioModes.Add(mode2.Name, new AudioModeInstance(mode2));
			}
			using (IEnumerator<LightMode> enumerator5 = this.LightModes.Values.Select((LightModeInstance x) => x.BaseMode).GetEnumerator())
			{
				while (enumerator5.MoveNext())
				{
					LightMode mode4 = enumerator5.Current;
					AllCondition triggersAndRequirements = new AllCondition(new BaseCondition[] { mode4.Requirements, mode4.Triggers });
					this.Conditions.Add(triggersAndRequirements);
					triggersAndRequirements.GetInstance(this).OnInstanceTriggered += delegate(BaseCondition.ConditionInstance sender, BaseCondition condition, bool state)
					{
						this.LightModes[mode4.Name].EnabledByTrigger = state;
						this.lightsNeedUpdate = true;
					};
					mode4.Requirements.GetInstance(this).OnInstanceTriggered += delegate(BaseCondition.ConditionInstance sender, BaseCondition condition, bool state)
					{
						if (!state && (this.LightModes[mode4.Name].Enabled || this.LightModes[mode4.Name].EnabledByTrigger))
						{
							this.LightModes[mode4.Name].EnabledByTrigger = false;
							this.lightsNeedUpdate = true;
						}
					};
				}
			}
			using (IEnumerator<AudioMode> enumerator6 = this.AudioModes.Values.Select((AudioModeInstance x) => x.BaseMode).GetEnumerator())
			{
				while (enumerator6.MoveNext())
				{
					AudioMode mode = enumerator6.Current;
					AllCondition triggersAndRequirements2 = new AllCondition(new BaseCondition[] { mode.Requirements, mode.Triggers });
					this.Conditions.Add(triggersAndRequirements2);
					triggersAndRequirements2.GetInstance(this).OnInstanceTriggered += delegate(BaseCondition.ConditionInstance sender, BaseCondition condition, bool state)
					{
						this.AudioModes[mode.Name].EnabledByTrigger = state;
						this.UpdateAudio();
					};
					mode.Requirements.GetInstance(this).OnInstanceTriggered += delegate(BaseCondition.ConditionInstance sender, BaseCondition condition, bool state)
					{
						if (!state)
						{
							this.AudioModes[mode.Name].EnabledByTrigger = false;
						}
						this.UpdateAudio();
					};
				}
			}
			this.EmptyMode = vehicle.GetEmptyMode();
			this.DefaultMode = this.LightModes[this.dlsModel.DefaultModeName];
			bool temp = vehicle.IsSirenOn;
			vehicle.IsSirenOn = false;
			vehicle.IsSirenOn = temp;
			VehicleOwner.OnIsPlayerVehicleChanged += this.SetIsPlayerOwned;
			foreach (BaseCondition baseCondition in this.Conditions)
			{
				baseCondition.Update(this);
			}
			this.SetIsPlayerOwned(vehicle, vehicle.IsPlayerVehicle());
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009B10 File Offset: 0x00007D10
		private void SetIsPlayerOwned(Vehicle v, bool isPlayerOwned)
		{
			if (v != this.Vehicle)
			{
				return;
			}
			if (isPlayerOwned)
			{
				v.DisableSirenSounds();
				this.DefaultMode.EnabledByTrigger = false;
				if (this.Vehicle.IsSirenOn)
				{
					foreach (LightControlGroupInstance cg in this.LightControlGroups.Values)
					{
						for (int i = 0; i < cg.BaseControlGroup.Modes.Count; i++)
						{
							if (cg.BaseControlGroup.Modes[i].Modes.Contains(this.DefaultMode.BaseMode.Name))
							{
								cg.ActiveIndexes.Add(i);
							}
						}
					}
				}
				string.Concat(new string[]
				{
					"Vehicle ",
					v.Handle.Value.ToString("X"),
					" (",
					v.Model.Name,
					") set to player owned"
				}).ToLog(LogLevel.DEBUG);
			}
			else
			{
				bool silent = v.IsSirenSilent;
				bool lights = v.IsSirenOn;
				this.ClearAll();
				v.EnableSirenSounds();
				this.DefaultMode.EnabledByTrigger = true;
				v.IsSirenSilent = silent;
				v.IsSirenOn = lights;
				string.Concat(new string[]
				{
					"Vehicle ",
					v.Handle.Value.ToString("X"),
					" (",
					v.Model.Name,
					") set to non-player owned"
				}).ToLog(LogLevel.DEBUG);
			}
			this.UpdateLights();
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public Vehicle Vehicle { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00009CEC File Offset: 0x00007EEC
		public DLSModel dlsModel { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00009CF4 File Offset: 0x00007EF4
		public uint VehicleHandle { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00009CFC File Offset: 0x00007EFC
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00009D04 File Offset: 0x00007F04
		public EmergencyLighting eL { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00009D0D File Offset: 0x00007F0D
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00009D15 File Offset: 0x00007F15
		public bool LightsOn
		{
			get
			{
				return this.areLightsOn;
			}
			set
			{
				if (value)
				{
					if (!this.Vehicle.IsSirenOn)
					{
						this.Vehicle.IsSirenOn = true;
					}
					SyncManager.SyncSirens(this.Vehicle);
				}
				else
				{
					this.Vehicle.IsSirenOn = false;
				}
				this.areLightsOn = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00009D53 File Offset: 0x00007F53
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00009D5B File Offset: 0x00007F5B
		public bool InteriorLight { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00009D64 File Offset: 0x00007F64
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00009D6C File Offset: 0x00007F6C
		public VehicleIndicatorLightsStatus IndStatus { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00009D75 File Offset: 0x00007F75
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00009D7D File Offset: 0x00007F7D
		public bool SirenOn { get; set; }

		// Token: 0x06000158 RID: 344 RVA: 0x00009D88 File Offset: 0x00007F88
		public void ClearAll()
		{
			foreach (LightModeInstance lightModeInstance in this.LightModes.Values)
			{
				lightModeInstance.Enabled = false;
			}
			foreach (LightControlGroupInstance lightControlGroupInstance in this.LightControlGroups.Values)
			{
				lightControlGroupInstance.Disable();
			}
			this.UpdateLights();
			foreach (AudioControlGroupInstance audioControlGroupInstance in this.AudioControlGroups.Values)
			{
				audioControlGroupInstance.Disable();
			}
			this.UpdateAudio();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00009E74 File Offset: 0x00008074
		public void RegisterInputs()
		{
			ControlsManager.ClearInputs();
			using (Dictionary<string, LightControlGroupInstance>.ValueCollection.Enumerator enumerator = this.LightControlGroups.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ManagedVehicle.__c__DisplayClass49_0 CS__8__locals1 = new ManagedVehicle.__c__DisplayClass49_0();
					CS__8__locals1.__4__this = this;
					CS__8__locals1.cG = enumerator.Current;
					string toggleKey = CS__8__locals1.cG.BaseControlGroup.Toggle;
					string cycleKey = CS__8__locals1.cG.BaseControlGroup.Cycle;
					string reverseCycleKey = CS__8__locals1.cG.BaseControlGroup.ReverseCycle;
					bool hasToggle2 = ControlsManager.RegisterInput(toggleKey);
					if (hasToggle2)
					{
						ControlsManager.Inputs[toggleKey].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							ControlsManager.PlayInputSound();
							CS__8__locals1.cG.Toggle(0);
							CS__8__locals1.__4__this.UpdateLights();
						};
					}
					if (ControlsManager.RegisterInput(cycleKey))
					{
						ControlsManager.Inputs[cycleKey].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							ControlsManager.PlayInputSound();
							CS__8__locals1.cG.MoveToNext(!hasToggle2);
							CS__8__locals1.__4__this.UpdateLights();
						};
					}
					if (ControlsManager.RegisterInput(reverseCycleKey))
					{
						ControlsManager.Inputs[reverseCycleKey].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							ControlsManager.PlayInputSound();
							CS__8__locals1.cG.MoveToPrevious(!hasToggle2);
							CS__8__locals1.__4__this.UpdateLights();
						};
					}
					using (List<LightModeSelection>.Enumerator enumerator2 = CS__8__locals1.cG.BaseControlGroup.Modes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							LightModeSelection mode2 = enumerator2.Current;
							if (ControlsManager.RegisterInput(mode2.Toggle))
							{
								ControlsManager.Inputs[mode2.Toggle].OnInputReleased += delegate(ControlsInput sender, string inputName)
								{
									ControlsManager.PlayInputSound();
									int index = CS__8__locals1.cG.BaseControlGroup.Modes.IndexOf(mode2);
									if (CS__8__locals1.cG.BaseControlGroup.Exclusive)
									{
										if (CS__8__locals1.cG.Enabled && CS__8__locals1.cG.ActiveIndexes.Contains(index))
										{
											CS__8__locals1.cG.ActiveIndexes = new List<int>();
										}
										else
										{
											CS__8__locals1.cG.ActiveIndexes = new List<int> { index };
										}
									}
									else if (CS__8__locals1.cG.ActiveIndexes.Contains(index))
									{
										CS__8__locals1.cG.ActiveIndexes.Remove(index);
									}
									else
									{
										CS__8__locals1.cG.ActiveIndexes.Add(index);
									}
									CS__8__locals1.__4__this.UpdateLights();
								};
							}
						}
					}
				}
			}
			using (Dictionary<string, AudioControlGroupInstance>.ValueCollection.Enumerator enumerator3 = this.AudioControlGroups.Values.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					ManagedVehicle.__c__DisplayClass49_3 CS__8__locals4 = new ManagedVehicle.__c__DisplayClass49_3();
					CS__8__locals4.__4__this = this;
					CS__8__locals4.cG = enumerator3.Current;
					string toggleKey2 = CS__8__locals4.cG.BaseControlGroup.Toggle;
					string cycleKey2 = CS__8__locals4.cG.BaseControlGroup.Cycle;
					string reverseCycleKey2 = CS__8__locals4.cG.BaseControlGroup.ReverseCycle;
					bool hasToggle = ControlsManager.RegisterInput(toggleKey2);
					if (hasToggle)
					{
						ControlsManager.Inputs[toggleKey2].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							ControlsManager.PlayInputSound();
							CS__8__locals4.cG.Toggle(0);
							CS__8__locals4.__4__this.UpdateAudio();
						};
					}
					if (ControlsManager.RegisterInput(cycleKey2))
					{
						ControlsManager.Inputs[cycleKey2].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							if (!CS__8__locals4.cG.Enabled)
							{
								return;
							}
							ControlsManager.PlayInputSound();
							CS__8__locals4.cG.MoveToNext(!hasToggle);
							CS__8__locals4.__4__this.UpdateAudio();
						};
					}
					if (ControlsManager.RegisterInput(reverseCycleKey2))
					{
						ControlsManager.Inputs[reverseCycleKey2].OnInputReleased += delegate(ControlsInput sender, string inputName)
						{
							if (!CS__8__locals4.cG.Enabled)
							{
								return;
							}
							ControlsManager.PlayInputSound();
							CS__8__locals4.cG.MoveToPrevious(!hasToggle);
							CS__8__locals4.__4__this.UpdateAudio();
						};
					}
					using (List<AudioModeSelection>.Enumerator enumerator4 = CS__8__locals4.cG.BaseControlGroup.Modes.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							AudioModeSelection mode = enumerator4.Current;
							if (ControlsManager.RegisterInput(mode.Toggle))
							{
								ControlsManager.Inputs[mode.Toggle].OnInputReleased += delegate(ControlsInput sender, string inputName)
								{
									ControlsManager.PlayInputSound();
									int index2 = CS__8__locals4.cG.BaseControlGroup.Modes.IndexOf(mode);
									if (CS__8__locals4.cG.BaseControlGroup.Exclusive)
									{
										if (CS__8__locals4.cG.Enabled && CS__8__locals4.cG.ActiveIndexes.Contains(index2))
										{
											CS__8__locals4.cG.ActiveIndexes = new List<int>();
										}
										else
										{
											CS__8__locals4.cG.ActiveIndexes = new List<int> { index2 };
										}
									}
									else if (CS__8__locals4.cG.ActiveIndexes.Contains(index2))
									{
										CS__8__locals4.cG.ActiveIndexes.Remove(index2);
									}
									else
									{
										CS__8__locals4.cG.ActiveIndexes.Add(index2);
									}
									CS__8__locals4.__4__this.UpdateAudio();
								};
							}
							if (ControlsManager.RegisterInput(mode.Hold))
							{
								ControlsManager.Inputs[mode.Hold].OnInputPressed += delegate(ControlsInput sender, string inputName)
								{
									int index3 = CS__8__locals4.cG.BaseControlGroup.Modes.IndexOf(mode);
									if (CS__8__locals4.cG.ActiveIndexes.Contains(index3))
									{
										return;
									}
									CS__8__locals4.cG.ManualingEnabled = true;
									CS__8__locals4.cG.ManualingIndex = ((CS__8__locals4.cG.ActiveIndexes.Count > 0) ? CS__8__locals4.cG.ActiveIndexes[0] : (-1));
									if (CS__8__locals4.cG.BaseControlGroup.Exclusive)
									{
										CS__8__locals4.cG.ActiveIndexes = new List<int>(1) { index3 };
									}
									else
									{
										CS__8__locals4.cG.ActiveIndexes.Add(index3);
									}
									CS__8__locals4.__4__this.UpdateAudio();
								};
								ControlsManager.Inputs[mode.Hold].OnInputReleased += delegate(ControlsInput sender, string inputName)
								{
									if (!CS__8__locals4.cG.ManualingEnabled)
									{
										return;
									}
									if (CS__8__locals4.cG.ManualingIndex == -1)
									{
										CS__8__locals4.cG.ActiveIndexes = new List<int>();
									}
									else if (CS__8__locals4.cG.BaseControlGroup.Exclusive)
									{
										CS__8__locals4.cG.ActiveIndexes = new List<int>(1) { CS__8__locals4.cG.ManualingIndex };
									}
									else
									{
										CS__8__locals4.cG.ActiveIndexes.Remove(CS__8__locals4.cG.BaseControlGroup.Modes.IndexOf(mode));
									}
									CS__8__locals4.cG.ManualingEnabled = false;
									CS__8__locals4.cG.ManualingIndex = 0;
									CS__8__locals4.__4__this.UpdateAudio();
								};
							}
						}
					}
				}
			}
			if (ControlsManager.RegisterInput("LOCKALL"))
			{
				ControlsManager.Inputs["LOCKALL"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					ControlsManager.KeysLocked = !ControlsManager.KeysLocked;
				};
			}
			if (ControlsManager.RegisterInput("KILLALL"))
			{
				ControlsManager.Inputs["KILLALL"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					this.ClearAll();
				};
			}
			if (ControlsManager.RegisterInput("INTLT"))
			{
				ControlsManager.Inputs["INTLT"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					this.InteriorLight = !this.InteriorLight;
					this.Vehicle.IsInteriorLightOn = this.InteriorLight;
				};
			}
			if (ControlsManager.RegisterInput("INDL"))
			{
				ControlsManager.Inputs["INDL"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					this.IndStatus = ((this.IndStatus == VehicleIndicatorLightsStatus.LeftOnly) ? VehicleIndicatorLightsStatus.Off : VehicleIndicatorLightsStatus.LeftOnly);
					this.Vehicle.IndicatorLightsStatus = this.IndStatus;
				};
			}
			if (ControlsManager.RegisterInput("INDR"))
			{
				ControlsManager.Inputs["INDR"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					this.IndStatus = ((this.IndStatus == VehicleIndicatorLightsStatus.RightOnly) ? VehicleIndicatorLightsStatus.Off : VehicleIndicatorLightsStatus.RightOnly);
					this.Vehicle.IndicatorLightsStatus = this.IndStatus;
				};
			}
			if (ControlsManager.RegisterInput("HZRD"))
			{
				ControlsManager.Inputs["HZRD"].OnInputReleased += delegate(ControlsInput sender, string inputName)
				{
					ControlsManager.PlayInputSound();
					this.IndStatus = ((this.IndStatus == VehicleIndicatorLightsStatus.Both) ? VehicleIndicatorLightsStatus.Off : VehicleIndicatorLightsStatus.Both);
					this.Vehicle.IndicatorLightsStatus = this.IndStatus;
				};
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000A3DC File Offset: 0x000085DC
		public void UpdateLights()
		{
			if (!this.Vehicle)
			{
				return;
			}
			this.lightsNeedUpdate = false;
			this.eL = this.Vehicle.GetDLSEmergencyLighting();
			List<LightMode> modes = new List<LightMode>();
			foreach (LightModeInstance instance in this.LightModes.Values.Where((LightModeInstance x) => x.EnabledByTrigger))
			{
				modes.Add(instance.BaseMode);
			}
			foreach (LightControlGroupInstance instance2 in this.LightControlGroups.Values.Where((LightControlGroupInstance x) => x.Enabled))
			{
				if (instance2.BaseControlGroup.Exclusive)
				{
					List<string> cGExclusiveModes = new List<string>();
					foreach (LightModeSelection modeSelection in instance2.BaseControlGroup.Modes)
					{
						cGExclusiveModes.AddRange(modeSelection.Modes);
					}
					modes.RemoveAll((LightMode x) => cGExclusiveModes.Contains(x.Name));
				}
				foreach (int modeIndex in instance2.ActiveIndexes)
				{
					foreach (string modeName in instance2.BaseControlGroup.Modes[modeIndex].Modes)
					{
						modes.Add(this.LightModes[modeName].BaseMode);
					}
				}
			}
			LightMode[] array = modes.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				LightMode mode = array[i];
				if (!mode.Requirements.GetInstance(this).LastTriggered)
				{
					modes.RemoveAll((LightMode m) => m == mode);
				}
			}
			modes = modes.OrderBy((LightMode d) => this.dlsModel.Modes.IndexOf(d)).ToList<LightMode>();
			foreach (LightModeInstance item in this.LightModes.Values)
			{
				if (item.Enabled && !modes.Contains(item.BaseMode))
				{
					item.Enabled = false;
				}
			}
			if (modes.Count == 0 || (!this.Vehicle.IsPlayerVehicle() && !this.Vehicle.IsSirenOn))
			{
				this.LightsOn = false;
				this.ApplyLightModes(new List<LightMode>());
				DlsControllerHud.InvalidateState(this);
				return;
			}
			this.LightsOn = true;
			this.ApplyLightModes(modes);
			DlsControllerHud.InvalidateState(this);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000A778 File Offset: 0x00008978
		public void UpdateAudio()
		{
			if (!this.Vehicle)
			{
				return;
			}
			if (this != ManagedVehicle.ActivePlayerVehicle)
			{
				return;
			}
			List<AudioMode> modes = new List<AudioMode>();
			foreach (AudioModeInstance instance in this.AudioModes.Values.Where((AudioModeInstance x) => x.EnabledByTrigger))
			{
				modes.Add(instance.BaseMode);
			}
			foreach (AudioControlGroupInstance instance2 in this.AudioControlGroups.Values.Where((AudioControlGroupInstance x) => x.Enabled))
			{
				if (instance2.BaseControlGroup.Exclusive)
				{
					List<string> cGExclusiveModes = new List<string>();
					foreach (AudioModeSelection modeSelection in instance2.BaseControlGroup.Modes)
					{
						cGExclusiveModes.AddRange(modeSelection.Modes);
					}
					modes.RemoveAll((AudioMode x) => cGExclusiveModes.Contains(x.Name));
				}
				foreach (int modeIndex in instance2.ActiveIndexes)
				{
					foreach (string modeName in instance2.BaseControlGroup.Modes[modeIndex].Modes)
					{
						modes.Add(this.AudioModes[modeName].BaseMode);
					}
				}
			}
			AudioMode[] array = modes.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				AudioMode mode = array[i];
				if (!mode.Requirements.GetInstance(this).LastTriggered)
				{
					modes.RemoveAll((AudioMode m) => m == mode);
				}
			}
			List<string> audioModes = modes.Select((AudioMode x) => x.Name).ToList<string>();
			foreach (AudioModeInstance item in this.AudioModes.Values)
			{
				if (item.Enabled && !audioModes.Contains(item.BaseMode.Name))
				{
					item.Enabled = false;
					this.StopMode(item.BaseMode.Name);
				}
			}
			if (modes.Count == 0)
			{
				this.SirenOn = false;
				this.Vehicle.IsSirenSilent = true;
				DlsControllerHud.InvalidateState(this);
				return;
			}
			this.SirenOn = true;
			this.Vehicle.IsSirenSilent = false;
			modes = modes.OrderBy((AudioMode d) => this.dlsModel.AudioSettings.AudioModes.IndexOf(d)).ToList<AudioMode>();
			foreach (AudioMode audioMode in modes)
			{
				this.AudioModes[audioMode.Name].Enabled = true;
				this.PlayMode(audioMode);
			}
			DlsControllerHud.InvalidateState(this);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000AB9C File Offset: 0x00008D9C
		public void ProcessExtendedSequences(bool force = false)
		{
			if (this.sirenInstance.TotalSirenBeats < 0)
			{
				return;
			}
			if (!force && this.sirenInstance.CurrentSirenBeat % 16 != 0)
			{
				return;
			}
			if (!force && this.sirenInstance.CurrentSirenBeat == this.lastSeqChangedBeat)
			{
				return;
			}
			this.lastSeqChangedBeat = this.sirenInstance.CurrentSirenBeat;
			foreach (KeyValuePair<int, string> seqItem in this.extendedSequences)
			{
				if (seqItem.Key > this.eL.Lights.Length)
				{
					break;
				}
				string seq = seqItem.Value;
				int i = seq.Length;
				seq = seq + seq + seq;
				int a = (this.sirenInstance.TotalSirenBeats - this.sirenInstance.CurrentSirenBeat) % i;
				string newSeq;
				if (this.sirenInstance.CurrentSirenBeat >= 16)
				{
					int b = a + 16;
					int c = a + 32;
					if (c < 0 || b > seq.Length)
					{
						continue;
					}
					newSeq = seq.Substring(c, 16) + seq.Substring(b, 16);
				}
				else
				{
					newSeq = seq.Substring(a, 32);
				}
				int j = seqItem.Key - 1;
				if (j < this.eL.Lights.Length)
				{
					this.eL.Lights[j].FlashinessSequence = newSeq;
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000AD10 File Offset: 0x00008F10
		public void PlayMode(AudioMode mode)
		{
			if (this.SoundIds.ContainsKey(mode.Name))
			{
				return;
			}
			this.SoundIds[mode.Name] = this.Vehicle.PlaySoundFromEntity(mode.Sound.ScriptName, mode.Sound.SoundSet, mode.Sound.SoundBank);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000AD6E File Offset: 0x00008F6E
		public void StopMode(string mode)
		{
			if (!this.SoundIds.ContainsKey(mode))
			{
				return;
			}
			Audio.StopSound(this.SoundIds[mode]);
			this.SoundIds.Remove(mode);
		}

		private sealed class __c__DisplayClass49_0
		{
			public ManagedVehicle __4__this;

			public LightControlGroupInstance cG;
		}

		private sealed class __c__DisplayClass49_3
		{
			public ManagedVehicle __4__this;

			public AudioControlGroupInstance cG;
		}

		// Token: 0x04000103 RID: 259
		public List<BaseCondition> Conditions = new List<BaseCondition>();

		// Token: 0x04000108 RID: 264
		public SirenInstance sirenInstance;

		// Token: 0x04000109 RID: 265
		public Dictionary<int, string> extendedSequences = new Dictionary<int, string>();

		// Token: 0x0400010A RID: 266
		public Dictionary<int, bool> ManagedExtras = new Dictionary<int, bool>();

		// Token: 0x0400010B RID: 267
		public Dictionary<int, int> ManagedPaint = new Dictionary<int, int>();

		// Token: 0x0400010C RID: 268
		public Animation ActiveAnim;

		// Token: 0x0400010D RID: 269
		private bool areLightsOn;

		// Token: 0x04000110 RID: 272
		public Dictionary<string, LightControlGroupInstance> LightControlGroups = new Dictionary<string, LightControlGroupInstance>();

		// Token: 0x04000111 RID: 273
		public Dictionary<string, LightModeInstance> LightModes = new Dictionary<string, LightModeInstance>();

		// Token: 0x04000112 RID: 274
		public LightModeInstance DefaultMode;

		// Token: 0x04000113 RID: 275
		public LightMode EmptyMode;

		// Token: 0x04000115 RID: 277
		public Dictionary<string, int> SoundIds = new Dictionary<string, int>();

		// Token: 0x04000116 RID: 278
		public Dictionary<string, AudioControlGroupInstance> AudioControlGroups = new Dictionary<string, AudioControlGroupInstance>();

		// Token: 0x04000117 RID: 279
		public Dictionary<string, AudioModeInstance> AudioModes = new Dictionary<string, AudioModeInstance>();

		// Token: 0x04000118 RID: 280
		internal bool lightsNeedUpdate;

		// Token: 0x04000119 RID: 281
		private int lastSeqChangedBeat = -1;
	}
}
