using System;
using System.Runtime.InteropServices;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000018 RID: 24
	public struct SirenInstance
	{
		// Token: 0x06000079 RID: 121 RVA: 0x000050B8 File Offset: 0x000032B8
		public static void MemoryInit()
		{
			IntPtr address = Game.FindPattern("48 89 B7 ?? ?? ?? ?? 48 8B 0B");
			if (Memory.AssertAddress(address, "CVehicle_SirensDataOffset"))
			{
				SirenInstance.CVehicle_SirensDataOffset = (int)Marshal.ReadInt16(address + 3);
				string.Format("  CVehicle_SirensDataOffset = {0}", SirenInstance.CVehicle_SirensDataOffset).ToLog(LogLevel.DEBUG);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005108 File Offset: 0x00003308
		public SirenInstance(Vehicle vehicle)
		{
			this.Vehicle = vehicle;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00005111 File Offset: 0x00003311
		public Vehicle Vehicle { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00005119 File Offset: 0x00003319
		private unsafe SirenInstance.sirenInstanceData* data
		{
			get
			{
				return (SirenInstance.sirenInstanceData*)*(IntPtr*)(void*)(this.Vehicle.MemoryAddress + SirenInstance.CVehicle_SirensDataOffset);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00005136 File Offset: 0x00003336
		public unsafe uint SirenOnTime
		{
			get
			{
				return this.data->sirenOnTime;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00005143 File Offset: 0x00003343
		public unsafe float SirenTimeDelta
		{
			get
			{
				return this.data->sirenTimeDelta;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00005150 File Offset: 0x00003350
		public unsafe int TotalSirenBeats
		{
			get
			{
				return this.data->lastSirenBeat;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000515D File Offset: 0x0000335D
		public unsafe int CurrentSirenBeat
		{
			get
			{
				return this.data->lastSirenBeat % 32;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000516D File Offset: 0x0000336D
		public int GameTimeOffset
		{
			get
			{
				if (this.TotalSirenBeats >= 0)
				{
					return (int)(Math.Round((double)(this.SirenOnTime + this.SirenTimeDelta), 0) - CachedGameTime.GameTime);
				}
				return 0;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000519C File Offset: 0x0000339C
		public unsafe void SetSirenOnTime(uint gameTime, uint threshold = 10U, bool createFiberIfJustToggled = true)
		{
			if (this.TotalSirenBeats < 0)
			{
				if (this.Vehicle.IsSirenOn)
				{
					"Siren is on but beats is <0. Siren may have just been toggled. Yielding one tick and trying again.".ToLog(LogLevel.DEBUG);
					SirenInstance s = this;
					GameFiber.StartNew(delegate
					{
						GameFiber.Yield();
						if (s.Vehicle)
						{
							s.SetSirenOnTime(gameTime, threshold, false);
						}
					});
				}
				return;
			}
			int offset = this.GameTimeOffset;
			uint onTime = (uint)((ulong)gameTime + (ulong)((long)offset));
			uint currentDiff = (uint)Math.Abs((long)((ulong)(this.SirenOnTime - onTime)));
			if (onTime > CachedGameTime.GameTime || currentDiff < threshold)
			{
				return;
			}
			this.data->sirenOnTime = onTime;
			string.Format("Reset siren on time for 0x{0} to {1} + {2} = {3}", new object[]
			{
				this.Vehicle.Handle.Value.ToString("X"),
				gameTime,
				offset,
				onTime
			}).ToLog(LogLevel.DEBUG);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000529C File Offset: 0x0000349C
		public void SetSirenOnTime()
		{
			uint newOnTime = (uint)(CachedGameTime.GameTime - 32f * this.SirenTimeDelta / (float)this.TotalSirenBeats);
			this.SetSirenOnTime(newOnTime, 10U, true);
		}

		// Token: 0x04000087 RID: 135
		public static int CVehicle_SirensDataOffset;

		// Token: 0x020000A6 RID: 166
		[StructLayout(LayoutKind.Explicit)]
		internal struct sirenInstanceData
		{
			// Token: 0x040001F5 RID: 501
			[FieldOffset(0)]
			public uint sirenOnTime;

			// Token: 0x040001F6 RID: 502
			[FieldOffset(4)]
			public float sirenTimeDelta;

			// Token: 0x040001F7 RID: 503
			[FieldOffset(8)]
			public int lastSirenBeat;
		}
	}
}
