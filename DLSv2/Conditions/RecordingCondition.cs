using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using DLSv2.Core;
using Microsoft.CSharp.RuntimeBinder;
using Rage.Native;

namespace DLSv2.Conditions
{
	// Token: 0x02000071 RID: 113
	public class RecordingCondition : GlobalCondition
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000D521 File Offset: 0x0000B721
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000D529 File Offset: 0x0000B729
		[XmlAttribute("active")]
		public bool IsRecording { get; set; } = true;

		// Token: 0x060002AC RID: 684 RVA: 0x0000D534 File Offset: 0x0000B734
		protected override bool Evaluate()
		{
			if (RecordingCondition.__o__4.__p__2 == null)
			{
				RecordingCondition.__o__4.__p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(RecordingCondition)));
			}
			Func<CallSite, object, bool> target = RecordingCondition.__o__4.__p__2.Target;
			CallSite __p__ = RecordingCondition.__o__4.__p__2;
			if (RecordingCondition.__o__4.__p__1 == null)
			{
				RecordingCondition.__o__4.__p__1 = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(RecordingCondition), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Func<CallSite, object, bool, object> target2 = RecordingCondition.__o__4.__p__1.Target;
			CallSite __p__2 = RecordingCondition.__o__4.__p__1;
			if (RecordingCondition.__o__4.__p__0 == null)
			{
				RecordingCondition.__o__4.__p__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "IS_REPLAY_RECORDING", new Type[] { typeof(bool) }, typeof(RecordingCondition), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null) }));
			}
			return target(__p__, target2(__p__2, RecordingCondition.__o__4.__p__0.Target(RecordingCondition.__o__4.__p__0, NativeFunction.Natives), this.IsRecording));
		}
		private static class __o__4
		{
			public static CallSite<Func<CallSite, object, object>> __p__0;
			public static CallSite<Func<CallSite, object, bool, object>> __p__1;
			public static CallSite<Func<CallSite, object, bool>> __p__2;
		}

	}
}
