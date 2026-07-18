using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SuperHorse : Zombie
{
	[CompilerGenerated]
	private sealed class _003CFadeDeath_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SuperHorse _003C_003E4__this;

		private float _003Ci_003E5__2;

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
		public _003CFadeDeath_003Ed__11(int _003C_003E1__state)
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

	private bool summoned;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	private void AnimFlagUp()
	{
	}

	protected override int SecondArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimShoot()
	{
	}

	public override void DestoryZombie()
	{
	}

	[IteratorStateMachine(typeof(_003CFadeDeath_003Ed__11))]
	private IEnumerator FadeDeath()
	{
		return null;
	}

	private void AnimDestoryHorse()
	{
	}

	private void AnimRevive()
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}
}
