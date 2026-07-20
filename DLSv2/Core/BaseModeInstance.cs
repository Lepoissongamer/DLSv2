using System;

namespace DLSv2.Core
{
	// Token: 0x02000044 RID: 68
	public abstract class BaseModeInstance<T> where T : BaseMode
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000AE7D File Offset: 0x0000907D
		public T BaseMode { get; }

		// Token: 0x06000167 RID: 359 RVA: 0x0000AE85 File Offset: 0x00009085
		public BaseModeInstance(T mode)
		{
			this.BaseMode = mode;
		}

		// Token: 0x0400011B RID: 283
		public bool Enabled;

		// Token: 0x0400011C RID: 284
		public bool EnabledByTrigger;
	}
}
