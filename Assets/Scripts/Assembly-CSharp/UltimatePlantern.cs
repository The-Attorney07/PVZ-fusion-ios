using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class UltimatePlantern : Plantern
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShrink_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public UltimatePlantern _003C_003E4__this;

		private Board _003Cboard_003E5__2;

		private SpriteRenderer _003CultimateLight_003E5__3;

		private List<GameObject> _003CzombiePreviews_003E5__4;

		private Vector3 _003CtargetPos_003E5__5;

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

	public GameObject laserPrefab;

	public SpriteRenderer ultimateLight;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	[AsyncStateMachine(typeof(_003CShrink_003Ed__4))]
	private void Shrink()
	{
	}

	public void OnSuperCharge()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void ResetLightLevel1()
	{
	}

	private void ResetLightLevel2()
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
