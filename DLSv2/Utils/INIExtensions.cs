using System;
using System.Collections.Generic;
using System.Globalization;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000020 RID: 32
	public static class INIExtensions
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00007184 File Offset: 0x00005384
		public static T[] ReadArray<T>(this InitializationFile File, string sectionName, string keyName, T[] defaultValue, INIExtensions.TryParseDelegate<T> convertFunc, char splitOn = ',', bool stripWhitespace = true)
		{
			string rawEntry = File.ReadString(sectionName, keyName, "");
			if (string.IsNullOrWhiteSpace(rawEntry))
			{
				return defaultValue;
			}
			List<T> convertedItems = new List<T>();
			string[] splitString = rawEntry.Split(new char[] { splitOn });
			if (splitString.Length == 0)
			{
				return convertedItems.ToArray();
			}
			foreach (string itemStr in splitString)
			{
				string input = itemStr;
				if (stripWhitespace)
				{
					input = itemStr.Trim();
				}
				T convertedItem;
				if (!convertFunc(input, out convertedItem))
				{
					return defaultValue;
				}
				convertedItems.Add(convertedItem);
			}
			return convertedItems.ToArray();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00007216 File Offset: 0x00005416
		public static int[] ReadIntArray(this InitializationFile File, string sectionName, string KeyName, int[] defaultValue)
		{
			return File.ReadArray(sectionName, KeyName, defaultValue, delegate(string s, out int result)
			{
				return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
			}, ',', true);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00007243 File Offset: 0x00005443
		public static float[] ReadFloatArray(this InitializationFile File, string sectionName, string KeyName, float[] defaultValue)
		{
			return File.ReadArray(sectionName, KeyName, defaultValue, delegate(string s, out float result)
			{
				return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			}, ',', true);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00007270 File Offset: 0x00005470
		public static string[] ReadStringArray(this InitializationFile File, string sectionName, string KeyName, string[] defaultValue)
		{
			return File.ReadArray(sectionName, KeyName, defaultValue, delegate(string s, out string result)
			{
				result = s;
				return true;
			}, ',', true);
		}

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000331 RID: 817
		public delegate bool TryParseDelegate<U>(string input, out U output);
	}
}
