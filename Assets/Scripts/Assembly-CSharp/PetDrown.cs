using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PetDrown : MiniPet
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAttributeEvent_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public PetDrown _003C_003E4__this;

		private int _003Ci_003E5__2;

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
	private struct _003CWeaponUpdate_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public GameObject weapon;

		public int weaponRow;

		public PetDrown _003C_003E4__this;

		public int level;

		public Vector3 velocity;

		public float gravity;

		private bool _003Clanded_003E5__2;

		private float _003ClandedTimer_003E5__3;

		private Transform _003Chead_003E5__4;

		private HashSet<Collider2D> _003Ccols_003E5__5;

		private int _003Cdamage_003E5__6;

		private float _003Cpercentage_003E5__7;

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

	protected override void Awake()
	{
	}

	[AsyncStateMachine(typeof(_003CAttributeEvent_003Ed__1))]
	protected override void AttributeEvent()
	{
	}

	private void BossShoot()
	{
	}

	protected override void AttackReady(bool moveOver)
	{
	}

	protected override void SetTarget()
	{
	}

	protected override void AnimAttack()
	{
	}

	protected override bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CWeaponUpdate_003Ed__7))]
	private void WeaponUpdate(GameObject weapon, Vector3 velocity, float gravity, int weaponRow, int level)
	{
	}
}
