using System;
using System.Linq;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x0200003D RID: 61
	public class SequenceItem
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000094D2 File Offset: 0x000076D2
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000094DC File Offset: 0x000076DC
		[XmlAttribute("sequence")]
		public string Sequence
		{
			get
			{
				return this.sequence;
			}
			set
			{
				string origSeq = string.Concat<char>(value.Where((char x) => x == '1' || x == '0'));
				if (string.IsNullOrEmpty(origSeq))
				{
					origSeq = "0";
				}
				string seq = origSeq;
				while (seq.Length < 32)
				{
					seq += origSeq;
				}
				this.sequence = seq;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00009541 File Offset: 0x00007741
		public bool IsExtended
		{
			get
			{
				return this.Sequence.Length > 32;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00009552 File Offset: 0x00007752
		public string StandardSequence
		{
			get
			{
				return this.Sequence.Substring(0, 32);
			}
		}

		// Token: 0x040000F6 RID: 246
		[XmlAttribute("id")]
		public string IDs;

		// Token: 0x040000F7 RID: 247
		private string sequence;
	}
}
