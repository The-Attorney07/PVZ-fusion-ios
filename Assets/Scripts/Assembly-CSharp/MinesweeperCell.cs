using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YieldAwaitable = Cysharp.Threading.Tasks.YieldAwaitable;

public class MinesweeperCell : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRevealSurroundingCellsNow_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MinesweeperCell _003C_003E4__this;

		private YieldAwaitable.Awaiter _003C_003Eu__1;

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

	private int row;

	private int col;

	private bool isMine;

	private int surroundingMines;

	private bool isRevealed;

	private ScaryPot scaryPot;

	private SpriteRenderer r;

	public bool IsMine => false;

	public int SurroundingMines => 0;

	public bool IsRevealed => false;

	public void Initialize(int row, int col, bool isMine, int surroundingMines)
	{
	}

	private void Update()
	{
	}

	public void OnPotDestroyed()
	{
	}

	private void OnMineHit()
	{
	}

	private void OnSafeHit()
	{
	}

	[AsyncStateMachine(typeof(_003CRevealSurroundingCellsNow_003Ed__18))]
	private void RevealSurroundingCellsNow()
	{
	}

	public void ManualReveal()
	{
	}
}
