using System;
using System.Linq;
using System.Xml.Serialization;
using DLSv2.Core;

namespace DLSv2.Conditions
{
	// Token: 0x02000064 RID: 100
	public class SequenceBeatCondition : VehicleCondition
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000CBF6 File Offset: 0x0000ADF6
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000CC28 File Offset: 0x0000AE28
		[XmlAttribute("sequence")]
		public string Sequence
		{
			get
			{
				return string.Concat<char>(this.boolSequence.Select(delegate(bool x)
				{
					if (!x)
					{
						return '0';
					}
					return '1';
				}));
			}
			set
			{
				this.boolSequence = (from c in value
					where c == '1' || c == '0'
					select c == '1').ToArray<bool>();
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000CC89 File Offset: 0x0000AE89
		protected override bool Evaluate(ManagedVehicle veh)
		{
			return this.boolSequence.Length != 0 && veh.sirenInstance.TotalSirenBeats >= 0 && this.boolSequence[veh.sirenInstance.TotalSirenBeats % this.boolSequence.Length];
		}

		// Token: 0x04000168 RID: 360
		internal bool[] boolSequence;
	}
}
