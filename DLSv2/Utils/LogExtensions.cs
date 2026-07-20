using System;

namespace DLSv2.Utils
{
	// Token: 0x02000024 RID: 36
	internal static class LogExtensions
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00007751 File Offset: 0x00005951
		public static void ToLog(this string message, LogLevel logLevel = LogLevel.INFO)
		{
			Log.Write(message, logLevel);
		}
	}
}
