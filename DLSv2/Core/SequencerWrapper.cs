using System;
using System.Diagnostics;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000050 RID: 80
	[DebuggerDisplay("{Sequencer.Sequence} = {Sequencer.SequenceRaw}")]
	public class SequencerWrapper
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		public static implicit operator SequencerWrapper(uint value)
		{
			return new SequencerWrapper(value);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		public static implicit operator SequencerWrapper(string value)
		{
			return new SequencerWrapper(value);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000BFD4 File Offset: 0x0000A1D4
		public static implicit operator uint(SequencerWrapper item)
		{
			return item.Sequencer.SequenceRaw;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000BFE1 File Offset: 0x0000A1E1
		public static implicit operator string(SequencerWrapper item)
		{
			return item.Sequencer.Sequence;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000BFEE File Offset: 0x0000A1EE
		public SequencerWrapper(uint value)
		{
			this.Sequencer = value;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000C002 File Offset: 0x0000A202
		public SequencerWrapper(string value)
		{
			this.Sequencer = value;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000C016 File Offset: 0x0000A216
		public SequencerWrapper()
		{
			this.Sequencer = new Sequencer();
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000C029 File Offset: 0x0000A229
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000C031 File Offset: 0x0000A231
		[XmlElement("sequencer")]
		public Sequencer Sequencer { get; set; }
	}
}
