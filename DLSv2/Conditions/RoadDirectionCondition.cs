using System;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x0200005E RID: 94
	public class RoadDirectionCondition : RoadPositionCondition
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000C936 File Offset: 0x0000AB36
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000C93E File Offset: 0x0000AB3E
		[XmlAttribute("is_one_way")]
		public bool IsOneWay { get; set; }

		// Token: 0x06000238 RID: 568 RVA: 0x0000C947 File Offset: 0x0000AB47
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return base.GetRoadPos(veh).OneWayRoad == this.IsOneWay;
		}
	}
}
