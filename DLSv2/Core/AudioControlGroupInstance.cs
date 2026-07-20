using System;

namespace DLSv2.Core
{
	// Token: 0x02000047 RID: 71
	public class AudioControlGroupInstance : BaseControlGroupInstance<AudioControlGroup, AudioModeSelection>
	{
		// Token: 0x06000170 RID: 368 RVA: 0x0000B092 File Offset: 0x00009292
		public AudioControlGroupInstance(AudioControlGroup cg)
			: base(cg)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000B09B File Offset: 0x0000929B
		public override void Disable()
		{
			base.Disable();
			this.ManualingEnabled = false;
			this.ManualingIndex = 0;
		}

		// Token: 0x04000120 RID: 288
		public bool ManualingEnabled;

		// Token: 0x04000121 RID: 289
		public int ManualingIndex;
	}
}
