using System;
using System.Collections.Generic;
using System.Linq;

namespace DLSv2.Core
{
	// Token: 0x02000045 RID: 69
	public abstract class BaseControlGroupInstance<T, U> where T : BaseControlGroup<U> where U : BaseModeSelection
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000AE94 File Offset: 0x00009094
		public T BaseControlGroup { get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000AE9C File Offset: 0x0000909C
		public bool Enabled
		{
			get
			{
				return this.ActiveIndexes.Count > 0;
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000AEAC File Offset: 0x000090AC
		public BaseControlGroupInstance(T cg)
		{
			this.BaseControlGroup = cg;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000AED4 File Offset: 0x000090D4
		public void Toggle(int newIndex = 0)
		{
			if (this.Enabled)
			{
				this.InactiveIndexes = this.ActiveIndexes.ToArray();
				this.ActiveIndexes.Clear();
				return;
			}
			if (this.InactiveIndexes.Length != 0)
			{
				this.ActiveIndexes = this.InactiveIndexes.ToList<int>();
				return;
			}
			this.ActiveIndexes = new List<int> { newIndex };
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000AF33 File Offset: 0x00009133
		public virtual void Disable()
		{
			this.InactiveIndexes = this.ActiveIndexes.ToArray();
			this.ActiveIndexes.Clear();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000AF54 File Offset: 0x00009154
		public void MoveToNext(bool cycleOnly = false)
		{
			int newIndex = ((this.ActiveIndexes.Count > 0) ? (this.ActiveIndexes[0] + 1) : 0);
			if (newIndex < this.BaseControlGroup.Modes.Count)
			{
				this.ActiveIndexes = new List<int>(1) { newIndex };
				return;
			}
			if (cycleOnly || this.BaseControlGroup is LightControlGroup)
			{
				this.ActiveIndexes = new List<int>();
				return;
			}
			this.ActiveIndexes = new List<int>(1) { 0 };
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000AFE4 File Offset: 0x000091E4
		public void MoveToPrevious(bool cycleOnly = false)
		{
			int newIndex = ((this.ActiveIndexes.Count > 0) ? (this.ActiveIndexes[0] - 1) : (this.BaseControlGroup.Modes.Count - 1));
			if (newIndex >= 0)
			{
				this.ActiveIndexes = new List<int>(1) { newIndex };
				return;
			}
			if (cycleOnly || this.BaseControlGroup is LightControlGroup)
			{
				this.ActiveIndexes = new List<int>();
				return;
			}
			this.ActiveIndexes = new List<int>(1) { this.BaseControlGroup.Modes.Count - 1 };
		}

		// Token: 0x0400011E RID: 286
		public List<int> ActiveIndexes = new List<int>();

		// Token: 0x0400011F RID: 287
		private int[] InactiveIndexes = new int[0];
	}
}
