using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using YieldAwaitable = Cysharp.Threading.Tasks.YieldAwaitable;

public class UltimateJalaPuff : UltimateJalapeno
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnMove_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public UltimateJalaPuff _003C_003E4__this;

		public int originalColumn;

		public int originalRow;

		public int newColumn;

		public int newRow;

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

	public GameObject shieldPrefab;

	private SortingGroup shield;

	private int shieldRow;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void OnFixedUpdate()
	{
	}

	protected override void Start()
	{
	}

	protected override void LimCount()
	{
	}

	public void UdpateSheildPosition()
	{
	}

	[AsyncStateMachine(typeof(_003COnMove_003Ed__9))]
	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnDeath()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override bool OnClicked(Mouse mouse)
	{
		return false;
	}

	public void DontSet()
	{
	}

	public override void SetTargetByMouse(Mouse mouse)
	{
	}

	public override void RecoverAll(Plant plant)
	{
	}
}
