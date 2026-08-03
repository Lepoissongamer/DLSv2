using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000023 RID: 35
	internal static class Log
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x000075EC File Offset: 0x000057EC
		static Log()
		{
			string message = string.Format("DLS - Dynamic Lighting System v{0}", Assembly.GetExecutingAssembly().GetName().Version);
			message += Environment.NewLine;
			message += "-----------------------------------------------------------";
			message += Environment.NewLine;
			using (StreamWriter writer = new StreamWriter("Plugins\\DLS.log", false))
			{
				writer.WriteLine(message);
				writer.Close();
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000766C File Offset: 0x0000586C
		public static void Write(string text, LogLevel logLevel = LogLevel.INFO)
		{
			if (logLevel == LogLevel.DEBUG)
			{
				return;
			}
			if (logLevel > LogLevel.INFO)
			{
				Game.LogTrivial(string.Format("[{0}] {1}", logLevel, text));
			}
			WriteDlsOnly(text, logLevel);
		}

		/// <summary>
		/// Writes detailed diagnostics to DLS.log without duplicating them in RagePluginHook.log.
		/// </summary>
		public static void WriteDlsOnly(string text, LogLevel logLevel = LogLevel.INFO)
		{
			if (logLevel == LogLevel.DEBUG)
			{
				return;
			}
			using (StreamWriter writer = new StreamWriter("Plugins\\DLS.log", true))
			{
				writer.WriteLine(string.Format("[{0}] [{1}] {2}", DateTime.Now.ToString(CultureInfo.InvariantCulture), logLevel, text));
				writer.Close();
			}
		}

		/// <summary>
		/// Writes a startup/installation diagnostic to RagePluginHook.log only.
		/// These messages intentionally do not go through the DLS file logger.
		/// </summary>
		public static void WriteRph(string text, LogLevel logLevel = LogLevel.INFO)
		{
			Game.LogTrivial(string.Format("[DLS] [{0}] {1}", logLevel, text));
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000076F0 File Offset: 0x000058F0
		internal static void Terminate()
		{
			if (!Directory.Exists("Logs"))
			{
				Directory.CreateDirectory("Logs");
			}
			if (!Directory.Exists("Logs\\DLS"))
			{
				Directory.CreateDirectory("Logs\\DLS");
			}
			File.Copy("Plugins\\DLS.log", string.Format("Logs\\DLS\\DLS_{0}.log", DateTimeOffset.UtcNow.ToUnixTimeSeconds()));
		}

		// Token: 0x0400009D RID: 157
		private const string Path = "Plugins\\DLS.log";
	}
}
