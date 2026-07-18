using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YieldAwaitable = Cysharp.Threading.Tasks.YieldAwaitable;

public class VectorPlant : Plant
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public VectorPlant _003C_003E4__this;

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

	private Corner corner;

	private SpriteRenderer r;

	protected override void Awake()
	{
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__3))]
	protected override void Start()
	{
	}

	private void FindOrCreateCorner(int theColumn, int theRow)
	{
	}

	public override bool OnClicked(Mouse mouse)
	{
		return false;
	}

	public override void SetTargetByMouse(Mouse mouse)
	{
	}

	protected override void Update()
	{
	}

	private void UpdateTowrds(Towards towards)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void SaveTargetInfo()
	{
	}

	private void LoadTargetInfo()
	{
	}
}
