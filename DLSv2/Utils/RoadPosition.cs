using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Utils
{
	// Token: 0x02000017 RID: 23
	internal class RoadPosition
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000038CC File Offset: 0x00001ACC
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000038D4 File Offset: 0x00001AD4
		public uint MinUpdateWait { get; set; } = 250U;

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000038DD File Offset: 0x00001ADD
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000038E5 File Offset: 0x00001AE5
		public uint MaxUpdateWait { get; set; } = 60000U;

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000038EE File Offset: 0x00001AEE
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000038F6 File Offset: 0x00001AF6
		public float MinMoveDist { get; set; } = 1f;

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000038FF File Offset: 0x00001AFF
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00003907 File Offset: 0x00001B07
		public float MinHeadingChange { get; set; } = 15f;

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003910 File Offset: 0x00001B10
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003918 File Offset: 0x00001B18
		public RoadPosition.NodeFlags NodeSearchFlags { get; set; } = RoadPosition.NodeFlags.INCLUDE_SWITCHED_OFF_NODES;

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003921 File Offset: 0x00001B21
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00003929 File Offset: 0x00001B29
		public int TryNextNodes { get; set; } = 5;

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003932 File Offset: 0x00001B32
		// (set) Token: 0x0600004C RID: 76 RVA: 0x0000393A File Offset: 0x00001B3A
		public float PosInLane { get; private set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003943 File Offset: 0x00001B43
		// (set) Token: 0x0600004E RID: 78 RVA: 0x0000394B File Offset: 0x00001B4B
		public int TotalLanes { get; private set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003954 File Offset: 0x00001B54
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000395C File Offset: 0x00001B5C
		public int LanesThisSide { get; private set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003965 File Offset: 0x00001B65
		// (set) Token: 0x06000052 RID: 82 RVA: 0x0000396D File Offset: 0x00001B6D
		public int LanesToLeft { get; private set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003976 File Offset: 0x00001B76
		// (set) Token: 0x06000054 RID: 84 RVA: 0x0000397E File Offset: 0x00001B7E
		public int LanesToRight { get; private set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003987 File Offset: 0x00001B87
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000398F File Offset: 0x00001B8F
		public float DistFromLanes { get; private set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003998 File Offset: 0x00001B98
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000039A0 File Offset: 0x00001BA0
		public bool InMedian { get; private set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000039A9 File Offset: 0x00001BA9
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000039B1 File Offset: 0x00001BB1
		public bool InShoulder { get; private set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000039BA File Offset: 0x00001BBA
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000039C2 File Offset: 0x00001BC2
		public bool InLane { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000039CB File Offset: 0x00001BCB
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000039D3 File Offset: 0x00001BD3
		public float LanePosition { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000039DC File Offset: 0x00001BDC
		public int CurrentLane
		{
			get
			{
				return (int)Math.Floor((double)this.LanePosition) + 1;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000039ED File Offset: 0x00001BED
		public char CurrentLaneAlpha
		{
			get
			{
				return (char)(65 + (this.CurrentLane - 1));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000039FB File Offset: 0x00001BFB
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003A03 File Offset: 0x00001C03
		public float HeadingOffset { get; private set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003A0C File Offset: 0x00001C0C
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003A14 File Offset: 0x00001C14
		public bool OneWayRoad { get; private set; }

		// Token: 0x06000065 RID: 101 RVA: 0x00003A20 File Offset: 0x00001C20
		public RoadPosition(Vector3 position, float heading)
		{
			this.SetTarget(position, heading);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003ABC File Offset: 0x00001CBC
		public RoadPosition(Entity entity)
		{
			this.SetTarget(entity);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003B58 File Offset: 0x00001D58
		public void SetTarget(Entity entity)
		{
			this.GetLocationFunc = delegate
			{
				if (!entity)
				{
					return new ValueTuple<bool, Vector3, float>(false, Vector3.Zero, 0f);
				}
				return new ValueTuple<bool, Vector3, float>(true, entity.Position, entity.Heading);
			};
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003B84 File Offset: 0x00001D84
		public void SetTarget(Vector3 position, float heading)
		{
			this.GetLocationFunc = () => new ValueTuple<bool, Vector3, float>(true, position, heading);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003BB8 File Offset: 0x00001DB8
		public void Process()
		{
			uint timeSinceUpdate = CachedGameTime.GameTime - this.lastUpdate;
			if (timeSinceUpdate < this.MinUpdateWait)
			{
				return;
			}
			ValueTuple<bool, Vector3, float> valueTuple = this.GetLocationFunc();
			bool valid = valueTuple.Item1;
			Vector3 pos = valueTuple.Item2;
			float heading = valueTuple.Item3;
			if (!valid)
			{
				return;
			}
			if (pos.DistanceTo(this.lastLocation) < this.MinMoveDist && Math.Abs(this.NormalizeHeadingDiff(this.lastHeading, heading, false)) < this.MinHeadingChange && timeSinceUpdate < this.MaxUpdateWait)
			{
				return;
			}
			if (!RoadPosition.GetNearestNode(pos, this.NodeSearchFlags, 0, out this.nearestNodePos, out this.nearestNodeHeading, out this.nearestNodeLanes, 10f))
			{
				return;
			}
			if (!RoadPosition.GetNodeProperties(this.nearestNodePos, out this.nearestNodeProperties))
			{
				return;
			}
			if (!RoadPosition.GetRoadSegment(this.nearestNodePos, 0f, this.nearestNodeLanes, !this.NodeSearchFlags.HasFlag(RoadPosition.NodeFlags.INCLUDE_SWITCHED_OFF_NODES), out this.nodePosA, out this.nodePosB, out this.lanesBA, out this.lanesAB, out this.median))
			{
				return;
			}
			Vector3 vector;
			if (this.TryNextNodes > 0)
			{
				vector = MathHelper.ConvertHeadingToDirection(this.nearestNodeHeading);
				Vector3 dirNearest = vector.ToNormalized();
				Vector3 testPosFwd = this.nearestNodePos + dirNearest * 2f;
				Vector3 testPosBack = this.nearestNodePos - dirNearest * 2f;
				bool flag = pos.DistanceTo2D(testPosFwd) < pos.DistanceTo2D(testPosBack);
				bool segCloserToFwd = Math.Max(this.nodePosB.DistanceTo2D(testPosFwd), this.nodePosA.DistanceTo2D(testPosFwd)) < Math.Max(this.nodePosB.DistanceTo2D(testPosBack), this.nodePosA.DistanceTo2D(testPosBack));
				this.attemptedNewNodePositions.Clear();
				this.attemptedNewSegments.Clear();
				if (flag != segCloserToFwd)
				{
					for (int i = 1; i <= this.TryNextNodes; i++)
					{
						Vector3 newSegStartPos;
						float num;
						int num2;
						RoadPosition.GetNearestNode(pos, this.NodeSearchFlags, i, out newSegStartPos, out num, out num2, 10f);
						Vector3 newNodePosA;
						Vector3 newNodePosB;
						int newLanesBA;
						int newLanesAB;
						float newMedianWidth;
						RoadPosition.GetRoadSegment(newSegStartPos, 0f, this.nearestNodeLanes, !this.NodeSearchFlags.HasFlag(RoadPosition.NodeFlags.INCLUDE_SWITCHED_OFF_NODES), out newNodePosA, out newNodePosB, out newLanesBA, out newLanesAB, out newMedianWidth);
						this.attemptedNewNodePositions.Add(newSegStartPos);
						this.attemptedNewSegments.Add(new ValueTuple<Vector3, Vector3>(newNodePosA, newNodePosB));
						if ((newNodePosA == this.nearestNodePos || newNodePosB == this.nearestNodePos) && (!(newNodePosA == this.nodePosA) || !(newNodePosB == this.nodePosB)))
						{
							this.nodePosA = newNodePosA;
							this.nodePosB = newNodePosB;
							this.lanesAB = newLanesAB;
							this.lanesBA = newLanesBA;
							this.median = newMedianWidth;
							break;
						}
					}
				}
			}
			Vector3 dirAB = this.nodePosB - this.nodePosA;
			Vector3 dirBA = this.nodePosA - this.nodePosB;
			this.ABheading = MathHelper.NormalizeHeading(MathHelper.ConvertDirectionToHeading(dirAB));
			this.BAheading = MathHelper.NormalizeHeading(MathHelper.ConvertDirectionToHeading(dirBA));
			this.lastUpdate = CachedGameTime.GameTime;
			this.lastLocation = pos;
			this.lastHeading = heading;
			bool roadBoundary = RoadPosition.GetRoadBoundary(this.nodePosA, this.ABheading, out this.boundaryPosA);
			bool gotBoundaryB = RoadPosition.GetRoadBoundary(this.nodePosB, this.BAheading, out this.boundaryPosB);
			this.laneWidthAB = 5.4f;
			this.laneWidthBA = 5.4f;
			Vector3 normAB;
			if (roadBoundary)
			{
				this.laneWidthAB = ((this.lanesAB > 0) ? ((this.boundaryPosA.DistanceTo(this.nodePosA) - 0.5f * this.median) / (float)this.lanesAB) : 0f);
				vector = this.boundaryPosA - this.nodePosA;
				normAB = vector.ToNormalized() * this.laneWidthAB;
			}
			else
			{
				vector = MathHelper.ConvertHeadingToDirection(MathHelper.RotateHeading(this.ABheading, -90f));
				normAB = vector.ToNormalized() * this.laneWidthAB;
				this.boundaryPosA = this.nodePosA + normAB * this.laneWidthAB * (float)this.lanesAB;
			}
			Vector3 normBA;
			if (gotBoundaryB)
			{
				this.laneWidthBA = ((this.lanesBA > 0) ? ((this.boundaryPosB.DistanceTo(this.nodePosB) - 0.5f * this.median) / (float)this.lanesBA) : 0f);
				vector = this.boundaryPosB - this.nodePosB;
				normBA = vector.ToNormalized() * this.laneWidthBA;
			}
			else
			{
				vector = MathHelper.ConvertHeadingToDirection(MathHelper.RotateHeading(this.BAheading, -90f));
				normBA = vector.ToNormalized() * this.laneWidthBA;
				this.boundaryPosB = this.nodePosB + normBA * this.laneWidthBA * (float)this.lanesBA;
			}
			Vector3 medNormAB = normAB.ToNormalized() * this.median / 2f;
			Vector3 medNormBA = normBA.ToNormalized() * this.median / 2f;
			this.medianAB = new Vector3[]
			{
				this.nodePosA + medNormAB,
				this.nodePosB + medNormAB
			};
			this.medianBA = new Vector3[]
			{
				this.nodePosB + medNormBA,
				this.nodePosA + medNormBA
			};
			this.oneWay = this.lanesAB == 0 || this.lanesBA == 0;
			if (this.oneWay)
			{
				this.laneWidthAB *= 2f;
				this.laneWidthBA *= 2f;
				medNormAB *= 2f;
				medNormBA *= 2f;
				normAB *= 2f;
				normBA *= 2f;
				if (this.lanesAB > 0)
				{
					this.medianAB = new Vector3[]
					{
						this.nodePosA - normAB * 0.5f * (float)this.lanesAB + medNormAB,
						this.nodePosB - normAB * 0.5f * (float)this.lanesAB + medNormAB
					};
					this.medianBA = this.medianAB;
					this.laneWidthBA = 0f;
				}
				else
				{
					this.medianBA = new Vector3[]
					{
						this.nodePosB - normBA * 0.5f * (float)this.lanesBA + medNormBA,
						this.nodePosA - normBA * 0.5f * (float)this.lanesBA + medNormBA
					};
					this.medianAB = this.medianBA;
					this.laneWidthAB = 0f;
				}
			}
			if (this.nodePosA.DistanceTo2D(this.nearestNodePos) < this.nodePosB.DistanceTo2D(this.nearestNodePos))
			{
				this.nodeHeadingA = this.nearestNodeHeading;
				this.nearestNodeLanes = this.lanesAB;
				this.nearestNodeLaneWidth = this.laneWidthAB;
				this.nearestBoundaryPos = this.boundaryPosA;
				if (!RoadPosition.GetNearestNode(this.nodePosB, this.NodeSearchFlags, out vector, out this.nodeHeadingB))
				{
					return;
				}
				if (!RoadPosition.GetNodeProperties(this.nodePosB, out this.nextNodeProperties))
				{
					return;
				}
			}
			else
			{
				this.nodeHeadingB = this.nearestNodeHeading;
				this.nearestNodeLanes = this.lanesBA;
				this.nearestNodeLaneWidth = this.laneWidthBA;
				this.nearestBoundaryPos = this.boundaryPosB;
				if (!RoadPosition.GetNearestNode(this.nodePosA, this.NodeSearchFlags, out vector, out this.nodeHeadingA))
				{
					return;
				}
				if (!RoadPosition.GetNodeProperties(this.nodePosA, out this.nextNodeProperties))
				{
					return;
				}
			}
			this.headingDiffA = this.NormalizeHeadingDiff(this.ABheading, this.nodeHeadingA, true);
			this.headingDiffB = this.NormalizeHeadingDiff(this.BAheading, this.nodeHeadingB, true);
			int num3 = (int)(this.nearestNodeProperties | this.nextNodeProperties);
			bool isJunction = this.nearestNodeProperties.HasFlag(NodeProperties.junction);
			bool isOnOffRoad = (num3 & 1) != (int)(this.nearestNodeProperties & this.nextNodeProperties & NodeProperties.offroad);
			float num4 = Math.Min(this.headingDiffA, this.headingDiffB);
			bool badLanes = this.nearestNodeLanes != this.lanesAB + this.lanesBA && Math.Min(this.laneWidthAB, this.laneWidthBA) < 0f;
			this.segmentOK = num4 <= 10f && !badLanes;
			if (this.segmentOK)
			{
				this.laneEdgesAB = this.GetLaneEdges(this.nodePosA, this.nodePosB, normAB, medNormAB, this.lanesAB, this.oneWay);
				this.laneEdgesBA = this.GetLaneEdges(this.nodePosB, this.nodePosA, normBA, medNormBA, this.lanesBA, this.oneWay);
				Vector3 planeOrigin = this.nodePosA;
				Vector3 planeNorm = normAB;
				if (this.oneWay)
				{
					planeOrigin = this.medianAB[0];
					if (this.lanesBA > 0)
					{
						planeNorm = normBA;
					}
				}
				else if (normAB == Vector3.Zero)
				{
					planeNorm = -normBA;
				}
				this.CalculatePlane(planeOrigin, dirAB, planeNorm);
				this.UpdateFinalPosition();
				return;
			}
			if (isJunction || isOnOffRoad)
			{
				return;
			}
			float fullWidth = this.nearestBoundaryPos.DistanceTo2D(this.nearestNodePos) * 2f;
			float num5 = (float)Math.Round((double)(fullWidth / 5.4f), 1);
			float guessLaneWidth = 5.4f;
			if (num5 % 1f != 0f && Math.Round((double)(fullWidth / 4f), 1) % 1.0 == 0.0)
			{
				guessLaneWidth = 4f;
			}
			int guessLanes = (int)Math.Round((double)(fullWidth / guessLaneWidth));
			this.oneWay = true;
			float segmentGuessLength = MathHelper.Clamp<float>(this.lastLocation.DistanceTo2D(this.nearestNodePos), 5f, 20f);
			vector = MathHelper.ConvertHeadingToDirection(this.nearestNodeHeading);
			Vector3 guessDir = vector.ToNormalized() * segmentGuessLength;
			vector = MathHelper.ConvertHeadingToDirection(MathHelper.RotateHeading(this.nearestNodeHeading, -90f));
			Vector3 guessNorm = vector.ToNormalized() * guessLaneWidth;
			Vector3 guessNode2 = this.nearestNodePos + guessDir;
			this.medianAB = new Vector3[]
			{
				this.nearestNodePos - guessNorm * 0.5f * (float)guessLanes,
				guessNode2 - guessNorm * 0.5f * (float)guessLanes
			};
			this.medianBA = this.medianAB;
			this.laneEdgesAB = this.GetLaneEdges(this.nearestNodePos, guessNode2, guessNorm, Vector3.Zero, guessLanes, true);
			this.laneEdgesBA = new ValueTuple<Vector3, Vector3>[0];
			this.lanesAB = guessLanes;
			this.laneWidthAB = guessLaneWidth;
			this.lanesBA = 0;
			this.laneWidthBA = 0f;
			this.median = 0f;
			this.ABheading = this.nearestNodeHeading;
			this.BAheading = -this.nearestNodeHeading;
			this.CalculatePlane(this.medianAB[0], guessDir, guessNorm);
			this.UpdateFinalPosition();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004734 File Offset: 0x00002934
		private float NormalizeHeadingDiff(float heading1, float heading2, bool ignoreDirection = true)
		{
			float diff = (MathHelper.NormalizeHeading(heading1) - MathHelper.NormalizeHeading(heading2)) % (float)(ignoreDirection ? 180 : 360);
			if (ignoreDirection)
			{
				diff = Math.Abs(diff);
			}
			if (ignoreDirection && diff > 90f)
			{
				diff = Math.Abs(diff - 180f);
			}
			return diff;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004784 File Offset: 0x00002984
		private ValueTuple<Vector3, Vector3>[] GetLaneEdges(Vector3 node1, Vector3 node2, Vector3 laneNorm, Vector3 medNorm, int lanes, bool oneWay)
		{
			float offset = (oneWay ? 0.5f : 0f);
			ValueTuple<Vector3, Vector3>[] edgeCoords = new ValueTuple<Vector3, Vector3>[lanes + 1];
			for (int i = 0; i <= lanes; i++)
			{
				edgeCoords[i].Item1 = node1 + medNorm + laneNorm * (float)i - offset * laneNorm * (float)lanes;
				edgeCoords[i].Item2 = node2 + medNorm + laneNorm * (float)i - offset * laneNorm * (float)lanes;
			}
			return edgeCoords;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004824 File Offset: 0x00002A24
		private void CalculatePlane(Vector3 origin, Vector3 dir1, Vector3 dir2)
		{
			Vector3 n = Vector3.Cross(dir1, dir2).ToNormalized();
			this.n = Vector3.Cross(n, dir1).ToNormalized();
			this.p = -Vector3.Dot(this.n, origin);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004869 File Offset: 0x00002A69
		private float GetDistToPlane(Vector3 point)
		{
			return Vector3.Dot(this.n, point) + this.p;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004880 File Offset: 0x00002A80
		private void UpdateFinalPosition()
		{
			this.distToPlane = this.GetDistToPlane(this.lastLocation);
			int lanes;
			float segmentHeading;
			float lanePos;
			if (this.oneWay)
			{
				float laneWidth;
				if (this.lanesAB > 0)
				{
					laneWidth = this.laneWidthAB;
					lanes = this.lanesAB;
					segmentHeading = this.ABheading;
				}
				else
				{
					laneWidth = this.laneWidthBA;
					lanes = this.lanesBA;
					segmentHeading = this.BAheading;
				}
				this.InMedian = this.distToPlane < 0f;
				lanePos = Math.Max(this.distToPlane, 0f) / laneWidth;
				this.DistFromLanes = (this.InMedian ? Math.Abs(this.distToPlane) : Math.Max(this.distToPlane - laneWidth * (float)lanes, 0f));
			}
			else
			{
				float laneWidth;
				if (this.distToPlane >= 0f)
				{
					laneWidth = this.laneWidthAB;
					lanes = this.lanesAB;
					segmentHeading = this.ABheading;
				}
				else
				{
					laneWidth = this.laneWidthBA;
					lanes = this.lanesBA;
					segmentHeading = this.BAheading;
				}
				this.InMedian = Math.Abs(this.distToPlane) <= this.median / 2f;
				lanePos = (Math.Abs(this.distToPlane) - this.median / 2f) / laneWidth;
				this.DistFromLanes = Math.Max(Math.Abs(this.distToPlane) - this.median / 2f - laneWidth * (float)lanes, 0f);
			}
			this.TotalLanes = this.lanesAB + this.lanesBA;
			this.LanesThisSide = lanes;
			this.HeadingOffset = this.NormalizeHeadingDiff(segmentHeading, this.lastHeading, false);
			this.LanePosition = MathHelper.Clamp<float>(lanePos, 0f, (float)lanes);
			this.InShoulder = lanePos > (float)lanes;
			this.LanesToLeft = (int)Math.Floor((double)this.LanePosition);
			this.LanesToRight = lanes - (int)Math.Ceiling((double)this.LanePosition);
			this.InLane = !this.InMedian && !this.InShoulder;
			this.PosInLane = (this.InLane ? (2f * (this.LanePosition % 1f - 0.5f)) : 0f);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004AAC File Offset: 0x00002CAC
		public static bool GetNodeProperties(Vector3 coords, out int density, out NodeProperties properties)
		{
			density = 0;
			properties = default(NodeProperties);
			ValueTuple<int, NodeProperties> cachedValue;
			if (!RoadPosition.cachedNodeProperties.TryGetValue(coords, out cachedValue))
			{
				if (RoadPosition.__o__128.__p__1 == null)
				{
					RoadPosition.__o__128.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
				}
				Func<CallSite, object, bool> target = RoadPosition.__o__128.__p__1.Target;
				CallSite __p__ = RoadPosition.__o__128.__p__1;
				if (RoadPosition.__o__128.__p__0 == null)
				{
					RoadPosition.__o__128.__p__0 = CallSite<__F_00001200<CallSite, object, Vector3, int, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_VEHICLE_NODE_PROPERTIES", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
					}));
				}
				int iNodeProperties = 0;
				bool flag = target(__p__, RoadPosition.__o__128.__p__0.Target(RoadPosition.__o__128.__p__0, NativeFunction.Natives, coords, ref density, ref iNodeProperties));
				properties = (NodeProperties)iNodeProperties;
				RoadPosition.cachedNodeProperties.Add(coords, new ValueTuple<int, NodeProperties>(density, properties));
				return flag;
			}
			density = cachedValue.Item1;
			properties = cachedValue.Item2;
			return true;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004BBC File Offset: 0x00002DBC
		public static bool GetNodeProperties(Vector3 coords, out NodeProperties properties)
		{
			int num;
			return RoadPosition.GetNodeProperties(coords, out num, out properties);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004BD2 File Offset: 0x00002DD2
		public static bool GetNearestNode(ISpatial location, RoadPosition.NodeFlags searchMode, out Vector3 nodePosition, out float nodeHeading)
		{
			return RoadPosition.GetNearestNode(location.Position, searchMode, out nodePosition, out nodeHeading);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004BE4 File Offset: 0x00002DE4
		public static bool GetNearestNode(Vector3 coords, RoadPosition.NodeFlags searchMode, out Vector3 nodePosition, out float nodeHeading)
		{
			nodePosition = default(Vector3);
			nodeHeading = 0f;
			if (RoadPosition.__o__131.__p__1 == null)
			{
				RoadPosition.__o__131.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
			}
			Func<CallSite, object, bool> target = RoadPosition.__o__131.__p__1.Target;
			CallSite __p__ = RoadPosition.__o__131.__p__1;
			if (RoadPosition.__o__131.__p__0 == null)
			{
				RoadPosition.__o__131.__p__0 = CallSite<__F_00001200<CallSite, object, Vector3, Vector3, float, int, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_CLOSEST_VEHICLE_NODE_WITH_HEADING", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, RoadPosition.__o__131.__p__0.Target(RoadPosition.__o__131.__p__0, NativeFunction.Natives, coords, ref nodePosition, ref nodeHeading, (int)searchMode));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004CC0 File Offset: 0x00002EC0
		public static bool GetNearestNode(ISpatial location, RoadPosition.NodeFlags searchMode, int N, out Vector3 nodePosition, out float nodeHeading, out int numLanes, float zMeasureMult = 3f)
		{
			return RoadPosition.GetNearestNode(location.Position, searchMode, N, out nodePosition, out nodeHeading, out numLanes, zMeasureMult);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public static bool GetNearestNode(Vector3 coords, RoadPosition.NodeFlags searchMode, int N, out Vector3 nodePosition, out float nodeHeading, out int numLanes, float zMeasureMult = 3f)
		{
			nodePosition = default(Vector3);
			nodeHeading = 0f;
			numLanes = 0;
			if (RoadPosition.__o__133.__p__1 == null)
			{
				RoadPosition.__o__133.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
			}
			Func<CallSite, object, bool> target = RoadPosition.__o__133.__p__1.Target;
			CallSite __p__ = RoadPosition.__o__133.__p__1;
			if (RoadPosition.__o__133.__p__0 == null)
			{
				RoadPosition.__o__133.__p__0 = CallSite<__F_00049000<CallSite, object, Vector3, int, Vector3, float, int, int, float, float, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_NTH_CLOSEST_VEHICLE_NODE_WITH_HEADING", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			return target(__p__, RoadPosition.__o__133.__p__0.Target(RoadPosition.__o__133.__p__0, NativeFunction.Natives, coords, N, ref nodePosition, ref nodeHeading, ref numLanes, (int)searchMode, zMeasureMult, 0f));
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004DEC File Offset: 0x00002FEC
		public static bool GetRoadSegment(Vector3 coords, float minLength, int minLanes, bool ignoreDisabledNodes, out Vector3 nodePosA, out Vector3 nodePosB, out int lanesBtoA, out int lanesAtoB, out float medianWidth)
		{
			nodePosA = default(Vector3);
			nodePosB = default(Vector3);
			lanesBtoA = 0;
			lanesAtoB = 0;
			medianWidth = 0f;
			if (RoadPosition.__o__134.__p__1 == null)
			{
				RoadPosition.__o__134.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
			}
			Func<CallSite, object, bool> target = RoadPosition.__o__134.__p__1.Target;
			CallSite __p__ = RoadPosition.__o__134.__p__1;
			if (RoadPosition.__o__134.__p__0 == null)
			{
				RoadPosition.__o__134.__p__0 = CallSite<__F_09248000<CallSite, object, Vector3, float, int, Vector3, Vector3, int, int, float, bool, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_CLOSEST_ROAD", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			return target(__p__, RoadPosition.__o__134.__p__0.Target(RoadPosition.__o__134.__p__0, NativeFunction.Natives, coords, minLength, minLanes, ref nodePosA, ref nodePosB, ref lanesBtoA, ref lanesAtoB, ref medianWidth, ignoreDisabledNodes));
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004F0C File Offset: 0x0000310C
		public static bool GetPositionBySideOfRoad(Vector3 nodePos, RoadPosition.RoadSideDirection direction, out Vector3 roadSidePos)
		{
			roadSidePos = default(Vector3);
			if (RoadPosition.__o__135.__p__1 == null)
			{
				RoadPosition.__o__135.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
			}
			Func<CallSite, object, bool> target = RoadPosition.__o__135.__p__1.Target;
			CallSite __p__ = RoadPosition.__o__135.__p__1;
			if (RoadPosition.__o__135.__p__0 == null)
			{
				RoadPosition.__o__135.__p__0 = CallSite<__F_00001000<CallSite, object, Vector3, int, Vector3, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_POSITION_BY_SIDE_OF_ROAD", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			return target(__p__, RoadPosition.__o__135.__p__0.Target(RoadPosition.__o__135.__p__0, NativeFunction.Natives, nodePos, (int)direction, ref roadSidePos));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004FDC File Offset: 0x000031DC
		public static bool GetRoadBoundary(Vector3 nodePos, float nodeHeading, out Vector3 roadBoundaryPos)
		{
			roadBoundaryPos = default(Vector3);
			if (RoadPosition.__o__136.__p__1 == null)
			{
				RoadPosition.__o__136.__p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RoadPosition)));
			}
			Func<CallSite, object, bool> target = RoadPosition.__o__136.__p__1.Target;
			CallSite __p__ = RoadPosition.__o__136.__p__1;
			if (RoadPosition.__o__136.__p__0 == null)
			{
				RoadPosition.__o__136.__p__0 = CallSite<__F_00001000<CallSite, object, Vector3, float, Vector3, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "GET_ROAD_BOUNDARY_USING_HEADING", new Type[] { typeof(bool) }, typeof(RoadPosition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			return target(__p__, RoadPosition.__o__136.__p__0.Target(RoadPosition.__o__136.__p__0, NativeFunction.Natives, nodePos, nodeHeading, ref roadBoundaryPos));
		}

		// Token: 0x0400004D RID: 77
		private Func<ValueTuple<bool, Vector3, float>> GetLocationFunc;

		// Token: 0x04000054 RID: 84
		private const float zMeasureMult = 10f;

		// Token: 0x04000055 RID: 85
		private uint lastUpdate;

		// Token: 0x04000056 RID: 86
		private Vector3 lastLocation;

		// Token: 0x04000057 RID: 87
		private float lastHeading;

		// Token: 0x04000058 RID: 88
		private Vector3 nearestNodePos;

		// Token: 0x04000059 RID: 89
		private int nearestNodeLanes;

		// Token: 0x0400005A RID: 90
		private float nearestNodeHeading;

		// Token: 0x0400005B RID: 91
		private int nearestNodeDensity;

		// Token: 0x0400005C RID: 92
		private NodeProperties nearestNodeProperties;

		// Token: 0x0400005D RID: 93
		private NodeProperties nextNodeProperties;

		// Token: 0x0400005E RID: 94
		private Vector3 nodePosA;

		// Token: 0x0400005F RID: 95
		private Vector3 nodePosB;

		// Token: 0x04000060 RID: 96
		private Vector3 boundaryPosA;

		// Token: 0x04000061 RID: 97
		private Vector3 boundaryPosB;

		// Token: 0x04000062 RID: 98
		private Vector3 nearestBoundaryPos;

		// Token: 0x04000063 RID: 99
		private int lanesAB;

		// Token: 0x04000064 RID: 100
		private int lanesBA;

		// Token: 0x04000065 RID: 101
		private float median;

		// Token: 0x04000066 RID: 102
		private ValueTuple<Vector3, Vector3>[] laneEdgesAB = new ValueTuple<Vector3, Vector3>[0];

		// Token: 0x04000067 RID: 103
		private ValueTuple<Vector3, Vector3>[] laneEdgesBA = new ValueTuple<Vector3, Vector3>[0];

		// Token: 0x04000068 RID: 104
		private Vector3[] medianAB = new Vector3[0];

		// Token: 0x04000069 RID: 105
		private Vector3[] medianBA = new Vector3[0];

		// Token: 0x0400006A RID: 106
		private float laneWidthAB;

		// Token: 0x0400006B RID: 107
		private float laneWidthBA;

		// Token: 0x0400006C RID: 108
		private float nearestNodeLaneWidth;

		// Token: 0x0400006D RID: 109
		private bool oneWay;

		// Token: 0x0400006E RID: 110
		private float nodeHeadingA;

		// Token: 0x0400006F RID: 111
		private float nodeHeadingB;

		// Token: 0x04000070 RID: 112
		private float headingDiffA;

		// Token: 0x04000071 RID: 113
		private float headingDiffB;

		// Token: 0x04000072 RID: 114
		private float ABheading;

		// Token: 0x04000073 RID: 115
		private float BAheading;

		// Token: 0x04000074 RID: 116
		private bool segmentOK;

		// Token: 0x04000075 RID: 117
		private List<Vector3> attemptedNewNodePositions = new List<Vector3>();

		// Token: 0x04000076 RID: 118
		private List<ValueTuple<Vector3, Vector3>> attemptedNewSegments = new List<ValueTuple<Vector3, Vector3>>();

		// Token: 0x04000077 RID: 119
		private Vector3 n;

		// Token: 0x04000078 RID: 120
		private float p;

		// Token: 0x04000079 RID: 121
		private float distToPlane;

		// Token: 0x04000086 RID: 134
		private static Dictionary<Vector3, ValueTuple<int, NodeProperties>> cachedNodeProperties = new Dictionary<Vector3, ValueTuple<int, NodeProperties>>();

		// Token: 0x0200009C RID: 156
		[Flags]
		public enum NodeFlags
		{
			// Token: 0x040001DD RID: 477
			NONE = 0,
			// Token: 0x040001DE RID: 478
			INCLUDE_SWITCHED_OFF_NODES = 1,
			// Token: 0x040001DF RID: 479
			INCLUDE_BOAT_NODES = 2,
			// Token: 0x040001E0 RID: 480
			IGNORE_SLIP_LANES = 4,
			// Token: 0x040001E1 RID: 481
			IGNORE_SWITCHED_OFF_DEADENDS = 8
		}

		// Token: 0x0200009D RID: 157
		public enum RoadSideDirection
		{
			// Token: 0x040001E3 RID: 483
			FORWARDS,
			// Token: 0x040001E4 RID: 484
			BACK,
			// Token: 0x040001E5 RID: 485
			EITHER = -1
		}
		private static class __o__128
		{
			public static CallSite<__F_00001200<CallSite, object, Vector3, int, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__131
		{
			public static CallSite<__F_00001200<CallSite, object, Vector3, Vector3, float, int, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__133
		{
			public static CallSite<__F_00049000<CallSite, object, Vector3, int, Vector3, float, int, int, float, float, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__134
		{
			public static CallSite<__F_09248000<CallSite, object, Vector3, float, int, Vector3, Vector3, int, int, float, bool, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__135
		{
			public static CallSite<__F_00001000<CallSite, object, Vector3, int, Vector3, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

		private static class __o__136
		{
			public static CallSite<__F_00001000<CallSite, object, Vector3, float, Vector3, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool>> __p__1;
		}

	}
}
