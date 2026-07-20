using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000063 RID: 99
	public class RoadHeadingOffsetCondition : RoadPosMinMaxCondition
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CB69 File Offset: 0x0000AD69
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CB71 File Offset: 0x0000AD71
		[XmlAttribute("abs")]
		public bool AbsValue { get; set; }

		// Token: 0x0600024C RID: 588 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			float headingDiff = base.GetRoadPos(veh).HeadingOffset;
			if (this.AbsValue)
			{
				headingDiff = Math.Abs(headingDiff);
			}
			return (base.Min == null || headingDiff >= base.Min.Value) && (base.Max == null || headingDiff <= base.Max.Value);
		}
	}
}
