using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using DLSv2.Core;
using Microsoft.CSharp.RuntimeBinder;
using Rage;
using Rage.Native;

namespace DLSv2.Conditions
{
	// Token: 0x02000070 RID: 112
	public class WeatherCondition : GlobalCondition
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000D39F File Offset: 0x0000B59F
		protected override uint UpdateWait
		{
			get
			{
				return 5000U;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000D3A6 File Offset: 0x0000B5A6
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000D3AE File Offset: 0x0000B5AE
		[XmlArray("AllowedConditions")]
		[XmlArrayItem("Type")]
		public string[] IncludeWeatherTypes { get; set; } = new string[0];

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000D3B7 File Offset: 0x0000B5B7
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000D3BF File Offset: 0x0000B5BF
		[XmlArray("ProhibitedConditions")]
		[XmlArrayItem("Type")]
		public string[] ExcludeWeatherTypes { get; set; } = new string[0];

		// Token: 0x060002A7 RID: 679 RVA: 0x0000D3C8 File Offset: 0x0000B5C8
		protected override bool Evaluate()
		{
			bool ok = true;
			if (this.IncludeWeatherTypes != null && this.IncludeWeatherTypes.Length != 0)
			{
				ok = false;
				foreach (string weather in this.IncludeWeatherTypes)
				{
					ok = ok || this.IsWeather(weather);
				}
			}
			if (this.ExcludeWeatherTypes != null && this.ExcludeWeatherTypes.Length != 0)
			{
				foreach (string weather2 in this.ExcludeWeatherTypes)
				{
					ok = ok && !this.IsWeather(weather2);
				}
			}
			return ok;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000D450 File Offset: 0x0000B650
		private bool IsWeather(string weather)
		{
			if (WeatherCondition.__o__11.__p__0 == null)
			{
				WeatherCondition.__o__11.__p__0 = CallSite<__A_00001240<CallSite, object, uint, uint, float>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "GET_CURR_WEATHER_STATE", null, typeof(WeatherCondition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsOut, null)
				}));
			}
			uint weather2 = 0U;
			uint weather3 = 0U;
			float pctWeather2 = 0f;
			WeatherCondition.__o__11.__p__0.Target(WeatherCondition.__o__11.__p__0, NativeFunction.Natives, ref weather2, ref weather3, ref pctWeather2);
			return (weather2 == Game.GetHashKey(weather) && pctWeather2 <= 0.5f) || (weather3 == Game.GetHashKey(weather) && pctWeather2 >= 0.5f);
		}
		private static class __o__11
		{
			public static CallSite<__A_00001240<CallSite, object, uint, uint, float>> __p__0;
		}

	}
}
