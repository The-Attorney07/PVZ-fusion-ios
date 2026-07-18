using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;

public static class TimePeriod
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartPeriod_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public float interval;

		public int cycleCount;

		public Action OnStart;

		public bool immediately;

		public Action OnCycle;

		public Action OnEnd;

		public CancellationToken cancellationToken;

		private int _003CexecutedCount_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[AsyncStateMachine(typeof(_003CStartPeriod_003Ed__0))]
	public static void StartPeriod(float interval, CancellationToken cancellationToken, Action OnStart = null, Action OnCycle = null, Action OnEnd = null, bool immediately = false, int cycleCount = 1)
	{
	}
}
