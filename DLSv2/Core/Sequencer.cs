using System;
using System.Diagnostics;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200004F RID: 79
	[DebuggerDisplay("{Sequence} = {SequenceRaw}")]
	public class Sequencer : ValueItem<uint>
	{
		// Token: 0x060001DB RID: 475 RVA: 0x0000BF4E File Offset: 0x0000A14E
		public static implicit operator Sequencer(uint value)
		{
			return new Sequencer(value);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000BF56 File Offset: 0x0000A156
		public static implicit operator Sequencer(string value)
		{
			return new Sequencer(value);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000BF5E File Offset: 0x0000A15E
		public static implicit operator uint(Sequencer item)
		{
			return item.Value;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000BF66 File Offset: 0x0000A166
		public static implicit operator string(Sequencer item)
		{
			return Convert.ToString((long)((ulong)item.Value), 2);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000BF75 File Offset: 0x0000A175
		public Sequencer(uint value)
			: base(value)
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000BF7E File Offset: 0x0000A17E
		public Sequencer(string value)
			: base(Convert.ToUInt32(value, 2))
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000BF8D File Offset: 0x0000A18D
		public Sequencer()
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000BF95 File Offset: 0x0000A195
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000BF9D File Offset: 0x0000A19D
		[XmlIgnore]
		public uint SequenceRaw
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000BFA6 File Offset: 0x0000A1A6
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000BFB5 File Offset: 0x0000A1B5
		[XmlIgnore]
		public string Sequence
		{
			get
			{
				return Convert.ToString((long)((ulong)this.Value), 2);
			}
			set
			{
				this.Value = Convert.ToUInt32(value, 2);
			}
		}
	}
}
