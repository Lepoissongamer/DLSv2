using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000019 RID: 25
	internal static class SirenSounds
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000052D1 File Offset: 0x000034D1
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000052D8 File Offset: 0x000034D8
		public static SirenSounds.InitAudSoundSetDelegate InitAudSoundSet { get; private set; }

		// Token: 0x06000086 RID: 134 RVA: 0x000052E0 File Offset: 0x000034E0
		public static void MemoryInit()
		{
			IntPtr address = Game.FindPattern("40 53 48 83 EC 20 48 8B D9 89 51 08");
			if (Memory.AssertAddress(address, "InitAudSoundSet"))
			{
				SirenSounds.InitAudSoundSet = Marshal.GetDelegateForFunctionPointer<SirenSounds.InitAudSoundSetDelegate>(address);
			}
			address = Game.FindPattern("48 8B 8B ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 8B ?? ?? ?? ?? 48 85 C9 74 ?? 48 8B D3");
			if (Memory.AssertAddress(address, "CVehicle_AudVehicleAudioEntityOffset"))
			{
				SirenSounds.CVehicle_AudVehicleAudioEntityOffset = Marshal.ReadInt32(address + 3);
				string.Format("  CVehicle_AudVehicleAudioEntity = {0}", SirenSounds.CVehicle_AudVehicleAudioEntityOffset).ToLog(LogLevel.DEBUG);
			}
			address = Game.FindPattern("75 6D 48 8D B1 ?? ?? 00 00");
			if (Memory.AssertAddress(address, "audVehicleAudioEntity_SirenSoundsOffset"))
			{
				SirenSounds.audVehicleAudioEntity_SirenSoundsOffset = Marshal.ReadInt32(address + 5);
				string.Format("  audVehicleAudioEntity_SirenSoundsOffset = {0}", SirenSounds.audVehicleAudioEntity_SirenSoundsOffset).ToLog(LogLevel.DEBUG);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005398 File Offset: 0x00003598
		static SirenSounds()
		{
			SirenSounds.SoundSet soundSet = default(SirenSounds.SoundSet);
			IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<SirenSounds.SoundSet>(soundSet));
			Marshal.StructureToPtr<SirenSounds.SoundSet>(soundSet, ptr, false);
			SirenSounds.EmptySoundSet = ptr;
			string.Format("EmptySoundSet = {0}", ptr).ToLog(LogLevel.DEBUG);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000053E7 File Offset: 0x000035E7
		private unsafe static SirenSounds.audSoundSet* GetAudioSoundSetPtr(this Vehicle vehicle)
		{
			return (SirenSounds.audSoundSet*)(void*)(Marshal.ReadIntPtr(vehicle.MemoryAddress + SirenSounds.CVehicle_AudVehicleAudioEntityOffset) + SirenSounds.audVehicleAudioEntity_SirenSoundsOffset);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005410 File Offset: 0x00003610
		public unsafe static void DisableSirenSounds(this Vehicle vehicle)
		{
			if (SirenSounds.DefaultSoundSets.ContainsKey(vehicle))
			{
				return;
			}
			IntPtr soundSet = (IntPtr)((void*)vehicle.GetAudioSoundSetPtr()->Data);
			if (soundSet == IntPtr.Zero)
			{
				for (;;)
				{
					GameFiber.Yield();
					GameFiber.Yield();
					if (!vehicle)
					{
						break;
					}
					soundSet = (IntPtr)((void*)vehicle.GetAudioSoundSetPtr()->Data);
					if (!Game.IsPaused && !Game.Console.IsOpen)
					{
						goto IL_0063;
					}
				}
				return;
			}
			IL_0063:
			SirenSounds.DefaultSoundSets[vehicle] = soundSet;
			string.Format("Setting {0}'s SirenSounds to Empty ({1}), existing SoundSet is {2}", vehicle.MemoryAddress, SirenSounds.EmptySoundSet, SirenSounds.DefaultSoundSets[vehicle]).ToLog(LogLevel.DEBUG);
			vehicle.GetAudioSoundSetPtr()->Data = (SirenSounds.SoundSet*)(void*)SirenSounds.EmptySoundSet;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000054D8 File Offset: 0x000036D8
		public unsafe static void EnableSirenSounds(this Vehicle vehicle)
		{
			if (!SirenSounds.DefaultSoundSets.ContainsKey(vehicle))
			{
				return;
			}
			string.Format("Setting {0}'s SirenSounds to {1}", vehicle.MemoryAddress, SirenSounds.DefaultSoundSets[vehicle]).ToLog(LogLevel.DEBUG);
			vehicle.GetAudioSoundSetPtr()->Data = (SirenSounds.SoundSet*)(void*)SirenSounds.DefaultSoundSets[vehicle];
			SirenSounds.DefaultSoundSets.Remove(vehicle);
		}

		// Token: 0x0400008A RID: 138
		public static int CVehicle_AudVehicleAudioEntityOffset;

		// Token: 0x0400008B RID: 139
		public static int audVehicleAudioEntity_SirenSoundsOffset;

		// Token: 0x0400008C RID: 140
		private static readonly Dictionary<Vehicle, IntPtr> DefaultSoundSets = new Dictionary<Vehicle, IntPtr>();

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr EmptySoundSet;

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x06000320 RID: 800
		public delegate void InitAudSoundSetDelegate(IntPtr soundSet, uint soundSetNameHash);

		// Token: 0x020000A9 RID: 169
		[StructLayout(LayoutKind.Explicit, Pack = 1)]
		internal struct SoundSet
		{
			// Token: 0x040001FB RID: 507
			[FieldOffset(0)]
			public byte Class;

			// Token: 0x040001FC RID: 508
			[FieldOffset(1)]
			public uint Flags;

			// Token: 0x040001FD RID: 509
			[FieldOffset(5)]
			public uint SoundCount;

			// Token: 0x040001FE RID: 510
			[FieldOffset(9)]
			public unsafe fixed ulong Sounds[1000];
		}

		// Token: 0x020000AA RID: 170
		internal struct audSoundSet
		{
			// Token: 0x06000323 RID: 803 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
			public unsafe void Init(uint soundSetNameHash)
			{
				fixed (SirenSounds.audSoundSet* ptr = &this)
				{
					SirenSounds.audSoundSet* self = ptr;
					SirenSounds.InitAudSoundSet((IntPtr)((void*)self), soundSetNameHash);
				}
			}

			// Token: 0x040001FF RID: 511
			public unsafe SirenSounds.SoundSet* Data;

			// Token: 0x04000200 RID: 512
			public uint NameHash;
		}
	}
}
