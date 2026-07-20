using System;

namespace DLSv2.Utils
{
	// Token: 0x02000016 RID: 22
	[Flags]
	public enum NodeProperties
	{
		// Token: 0x04000041 RID: 65
		NONE = 0,
		// Token: 0x04000042 RID: 66
		offroad = 1,
		// Token: 0x04000043 RID: 67
		player_road = 2,
		// Token: 0x04000044 RID: 68
		no_trucks = 4,
		// Token: 0x04000045 RID: 69
		disabled = 8,
		// Token: 0x04000046 RID: 70
		inside = 16,
		// Token: 0x04000047 RID: 71
		dead_end = 32,
		// Token: 0x04000048 RID: 72
		highway = 64,
		// Token: 0x04000049 RID: 73
		junction = 128,
		// Token: 0x0400004A RID: 74
		traffic_light = 256,
		// Token: 0x0400004B RID: 75
		stop_sign = 512,
		// Token: 0x0400004C RID: 76
		water = 1024
	}
}
