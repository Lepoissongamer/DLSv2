using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DLSv2.Core;
using DLSv2.Utils;
using Rage;

namespace DLSv2.Conditions
{
	// Token: 0x02000057 RID: 87
	public class NodeFlagsCondition : VehicleCondition<NodeFlagsCondition.NodeFlagConditionInstance>
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
		protected override uint UpdateWait
		{
			get
			{
				return 60U;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		[XmlAttribute("nearest_n")]
		public int NumNodesToCheck { get; set; } = 1;

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000C3F5 File Offset: 0x0000A5F5
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		[XmlAttribute("max_dist_to_node")]
		public float MaxDistToNode { get; set; } = 50f;

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000C406 File Offset: 0x0000A606
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000C40E File Offset: 0x0000A60E
		[XmlAttribute("no_node_status")]
		public bool StatusIfNoNode { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000C417 File Offset: 0x0000A617
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000C41F File Offset: 0x0000A61F
		[XmlAttribute("include_disabled_nodes")]
		public bool IncludeSwitchedOffNodes { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000C428 File Offset: 0x0000A628
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000C430 File Offset: 0x0000A630
		[XmlAttribute("all")]
		public bool RequireAll { get; set; } = true;

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000C439 File Offset: 0x0000A639
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000C441 File Offset: 0x0000A641
		[XmlArray("Flags")]
		[XmlArrayItem("Item")]
		public List<NodeFlagsCondition.NodePropertyState> PropertyRequirements { get; set; } = new List<NodeFlagsCondition.NodePropertyState>();

		// Token: 0x06000218 RID: 536 RVA: 0x0000C44C File Offset: 0x0000A64C
		protected override bool Evaluate(ManagedVehicle veh)
		{
			Vector3 pos = veh.Vehicle.Position;
			NodeFlagsCondition.NodeFlagConditionInstance inst = this.GetInstance(veh) as NodeFlagsCondition.NodeFlagConditionInstance;
			if (pos.DistanceTo(inst.LastPosition) < 0.5f)
			{
				return inst.LastCalculated;
			}
			inst.LastPosition = pos;
			RoadPosition.NodeFlags findNodeFlags = (this.IncludeSwitchedOffNodes ? RoadPosition.NodeFlags.INCLUDE_SWITCHED_OFF_NODES : RoadPosition.NodeFlags.NONE);
			NodeProperties allProperties = NodeProperties.NONE;
			bool gotAtLeastOneNode = false;
			int i = 0;
			Vector3 nodePos;
			float num;
			int num2;
			NodeProperties properties;
			while (i < this.NumNodesToCheck && RoadPosition.GetNearestNode(pos, findNodeFlags, i, out nodePos, out num, out num2, 3f) && nodePos.DistanceTo(pos) <= this.MaxDistToNode && RoadPosition.GetNodeProperties(nodePos, out properties))
			{
				allProperties |= properties;
				gotAtLeastOneNode = true;
				i++;
			}
			if (!gotAtLeastOneNode)
			{
				return this.StatusIfNoNode;
			}
			bool all = true;
			bool any = false;
			foreach (NodeFlagsCondition.NodePropertyState req in this.PropertyRequirements)
			{
				bool ok = allProperties.HasFlag(req.Property) == req.MustHaveFlag;
				any = any || ok;
				all = all && ok;
			}
			if (!this.RequireAll)
			{
				return any;
			}
			return all;
		}

		// Token: 0x020000D2 RID: 210
		public class NodeFlagConditionInstance : BaseCondition.ConditionInstance
		{
			// Token: 0x04000259 RID: 601
			public Vector3 LastPosition;
		}

		// Token: 0x020000D3 RID: 211
		public class NodePropertyState
		{
			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000387 RID: 903 RVA: 0x0000EE99 File Offset: 0x0000D099
			// (set) Token: 0x06000388 RID: 904 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
			[XmlAttribute("has_flag")]
			public bool MustHaveFlag { get; set; } = true;

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000389 RID: 905 RVA: 0x0000EEAA File Offset: 0x0000D0AA
			// (set) Token: 0x0600038A RID: 906 RVA: 0x0000EEB2 File Offset: 0x0000D0B2
			[XmlText]
			public NodeProperties Property { get; set; }
		}
	}
}
