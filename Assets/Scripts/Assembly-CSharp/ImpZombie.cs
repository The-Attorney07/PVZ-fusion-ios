using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ImpZombie : Zombie
{
	[CompilerGenerated]
	private sealed class _003CEnableSprites_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImpZombie _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnableSprites_003Ed__8(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CIAdjustPosition_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImpZombie _003C_003E4__this;

		private float _003CcurrentY_003E5__2;

		private float _003CtargetY_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CIAdjustPosition_003Ed__11(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public int fromRow;

	private float Vy;

	private Transform realShadow;

	private float Vx;

	public Coroutine coroutine;

	protected override void Awake()
	{
	}

	public override void BeSmall(float scale = 0.5f)
	{
	}

	protected override void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CEnableSprites_003Ed__8))]
	private IEnumerator EnableSprites()
	{
		return null;
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	private void StartLand()
	{
	}

	[IteratorStateMachine(typeof(_003CIAdjustPosition_003Ed__11))]
	private IEnumerator IAdjustPosition()
	{
		return null;
	}

	protected virtual void Land()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void LoseHeadEvent()
	{
	}

	public void Thrown()
	{
	}

	protected override void PositionUpdate()
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}
}
