using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Serialization;

namespace DLSv2.Core
{
	// Token: 0x02000052 RID: 82
	public abstract class GroupConditions : VehicleCondition
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x0000C074 File Offset: 0x0000A274
		internal static void AddCustomAttributes(XmlAttributeOverrides overrides)
		{
			XmlAttributes attrs = new XmlAttributes();
			foreach (Type t in Assembly.GetExecutingAssembly().GetTypes())
			{
				if (t.IsSubclassOf(typeof(BaseCondition)) && !t.IsAbstract)
				{
					attrs.XmlElements.Add(new XmlElementAttribute
					{
						ElementName = t.Name.Replace("Condition", ""),
						Type = t
					});
				}
			}
			overrides.Add(typeof(GroupConditions), "NestedConditions", attrs);
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000C107 File Offset: 0x0000A307
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000C10F File Offset: 0x0000A30F
		public List<BaseCondition> NestedConditions { get; set; } = new List<BaseCondition>();
	}
}
