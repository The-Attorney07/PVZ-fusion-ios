using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;

namespace GameLevel
{
	public abstract class NightSnowLevelData : LevelData
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CUpdate_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Board board;

			private float _003Ctimer_003E5__2;

			private float _003CstartX_003E5__3;

			private int _003CmaxLegionCount_003E5__4;

			private List<Zombie> _003Ccurrents_003E5__5;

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

		public override LevelType LevelType => default(LevelType);

		public override SceneType SceneType => default(SceneType);

		public override void OnAnimUIOver(Board board)
		{
		}

		[AsyncStateMachine(typeof(_003CUpdate_003Ed__5))]
		private void Update(Board board)
		{
		}
	}
}
