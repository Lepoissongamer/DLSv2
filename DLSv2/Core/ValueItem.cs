using System;
using System.Diagnostics;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000051 RID: 81
	[DebuggerDisplay("{Value}")]
	public class ValueItem<T>
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000C03A File Offset: 0x0000A23A
		public static implicit operator ValueItem<T>(T value)
		{
			return new ValueItem<T>(value);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000C042 File Offset: 0x0000A242
		public static implicit operator T(ValueItem<T> item)
		{
			return item.Value;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000C04A File Offset: 0x0000A24A
		public ValueItem()
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000C052 File Offset: 0x0000A252
		public ValueItem(T value)
		{
			this.Value = value;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000C061 File Offset: 0x0000A261
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000C069 File Offset: 0x0000A269
		[XmlAttribute("value")]
		public virtual T Value { get; set; }
	}
}
