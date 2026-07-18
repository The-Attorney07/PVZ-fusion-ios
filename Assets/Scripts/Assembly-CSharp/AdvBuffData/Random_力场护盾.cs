using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;

namespace AdvBuffData
{
	public class Random_力场护盾 : BaseBuff<AdvBuff>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnSelect_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Board board;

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

		public override AdvBuff BuffType => default(AdvBuff);

		public override string GetDescription()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003COnSelect_003Ed__3))]
		public override void OnSelect(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}
	}
}
