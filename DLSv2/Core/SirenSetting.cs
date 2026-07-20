using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200004B RID: 75
	public class SirenSetting
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000B942 File Offset: 0x00009B42
		// (set) Token: 0x06000177 RID: 375 RVA: 0x0000B94A File Offset: 0x00009B4A
		[XmlElement("timeMultiplier", IsNullable = true)]
		public ValueItem<float> TimeMultiplier { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000B953 File Offset: 0x00009B53
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000B95B File Offset: 0x00009B5B
		[XmlElement("lightFalloffMax", IsNullable = true)]
		public ValueItem<float> LightFalloffMax { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000B964 File Offset: 0x00009B64
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000B96C File Offset: 0x00009B6C
		[XmlElement("lightFalloffExponent", IsNullable = true)]
		public ValueItem<float> LightFalloffExponent { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000B975 File Offset: 0x00009B75
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000B97D File Offset: 0x00009B7D
		[XmlElement("lightInnerConeAngle", IsNullable = true)]
		public ValueItem<float> LightInnerConeAngle { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000B986 File Offset: 0x00009B86
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000B98E File Offset: 0x00009B8E
		[XmlElement("lightOuterConeAngle", IsNullable = true)]
		public ValueItem<float> LightOuterConeAngle { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000B997 File Offset: 0x00009B97
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0000B99F File Offset: 0x00009B9F
		[XmlElement("lightOffset", IsNullable = true)]
		public ValueItem<float> LightOffset { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000B9A8 File Offset: 0x00009BA8
		// (set) Token: 0x06000183 RID: 387 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		[XmlElement("textureName", IsNullable = true)]
		public string TextureName
		{
			get
			{
				return this.textureName;
			}
			set
			{
				this.textureName = value;
				this.textureHash = new uint?(DLSv2.Core.TextureHash.StringToHash(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000B9CA File Offset: 0x00009BCA
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000B9D2 File Offset: 0x00009BD2
		[XmlIgnore]
		public uint? TextureHash
		{
			get
			{
				return this.textureHash;
			}
			set
			{
				this.TextureName = ((value != null) ? DLSv2.Core.TextureHash.HashToString(value.Value) : null);
				this.textureHash = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000B9F9 File Offset: 0x00009BF9
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000BA01 File Offset: 0x00009C01
		[XmlElement("sequencerBpm", IsNullable = true)]
		public ValueItem<uint> SequencerBPM { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000BA0A File Offset: 0x00009C0A
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000BA12 File Offset: 0x00009C12
		[XmlElement("leftHeadLight", IsNullable = true)]
		public SequencerWrapper LeftHeadLightSequencer { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000BA1B File Offset: 0x00009C1B
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0000BA23 File Offset: 0x00009C23
		[XmlElement("rightHeadLight", IsNullable = true)]
		public SequencerWrapper RightHeadLightSequencer { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000BA2C File Offset: 0x00009C2C
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000BA34 File Offset: 0x00009C34
		[XmlElement("leftTailLight", IsNullable = true)]
		public SequencerWrapper LeftTailLightSequencer { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000BA3D File Offset: 0x00009C3D
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000BA45 File Offset: 0x00009C45
		[XmlElement("rightTailLight", IsNullable = true)]
		public SequencerWrapper RightTailLightSequencer { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000BA4E File Offset: 0x00009C4E
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000BA56 File Offset: 0x00009C56
		[XmlElement("leftHeadLightMultiples", IsNullable = true)]
		public ValueItem<byte> LeftHeadLightMultiples { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000BA5F File Offset: 0x00009C5F
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000BA67 File Offset: 0x00009C67
		[XmlElement("rightHeadLightMultiples", IsNullable = true)]
		public ValueItem<byte> RightHeadLightMultiples { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000BA70 File Offset: 0x00009C70
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000BA78 File Offset: 0x00009C78
		[XmlElement("leftTailLightMultiples", IsNullable = true)]
		public ValueItem<byte> LeftTailLightMultiples { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000BA81 File Offset: 0x00009C81
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000BA89 File Offset: 0x00009C89
		[XmlElement("rightTailLightMultiples", IsNullable = true)]
		public ValueItem<byte> RightTailLightMultiples { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000BA92 File Offset: 0x00009C92
		// (set) Token: 0x06000199 RID: 409 RVA: 0x0000BA9A File Offset: 0x00009C9A
		[XmlElement("useRealLights", IsNullable = true)]
		public ValueItem<bool> UseRealLights { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000BAA3 File Offset: 0x00009CA3
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000BAB0 File Offset: 0x00009CB0
		[XmlArray("sirens", IsNullable = true)]
		[XmlArrayItem("Item")]
		public SirenEntry[] Sirens
		{
			get
			{
				return this.SirenList.ToArray();
			}
			set
			{
				for (int i = 0; i < value.Length; i++)
				{
					SirenEntry entry = value[i];
					if (entry.sirenIDs == null || entry.sirenIDs.Length == 0)
					{
						entry.sirenIDs = new int[] { i + 1 };
					}
				}
				this.SirenList = value.ToList<SirenEntry>();
			}
		}

		// Token: 0x04000128 RID: 296
		private string textureName;

		// Token: 0x04000129 RID: 297
		private uint? textureHash;

		// Token: 0x04000134 RID: 308
		[XmlIgnore]
		public List<SirenEntry> SirenList = new List<SirenEntry>();
	}
}
