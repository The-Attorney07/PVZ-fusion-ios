using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameLevel
{
	public class VectorVsZombie : ChallengeLevelData
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGameLogic_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VectorVsZombie _003C_003E4__this;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003COnAnimUIOver_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VectorVsZombie _003C_003E4__this;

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

		private readonly Dictionary<Vector2Int, ZombieType> recyclc;

		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override SceneType SceneType => default(SceneType);

		public override string Name => null;

		public override int MaxWave => 0;

		public override List<PlantType> PreselectCards => null;

		public override List<ZombieType> SpawnZombies => null;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		private void FixZombieBack(object obj)
		{
		}

		[AsyncStateMachine(typeof(_003COnAnimUIOver_003Ed__11))]
		public override void OnAnimUIOver(Board board)
		{
		}

		public override void ReinforcePlant(Plant plant)
		{
		}

		[AsyncStateMachine(typeof(_003CGameLogic_003Ed__18))]
		public void GameLogic(Board board)
		{
		}
	}
}
