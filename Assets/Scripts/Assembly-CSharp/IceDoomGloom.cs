using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IceDoomGloom : IceGloom
{
	[CompilerGenerated]
	private sealed class _003CAttackZombie2_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Vector2[] vectors;

		public IceDoomGloom _003C_003E4__this;

		private float _003Ctime_003E5__2;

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
		public _003CAttackZombie2_003Ed__2(int _003C_003E1__state)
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

	private int power;

	protected override Bullet Shoot1()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAttackZombie2_003Ed__2))]
	private IEnumerator AttackZombie2(Vector2[] vectors)
	{
		return null;
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
