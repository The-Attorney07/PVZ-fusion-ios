using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SummonedHorse : Zombie
{
	[CompilerGenerated]
	private sealed class _003CFadeDeath_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummonedHorse _003C_003E4__this;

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
		public _003CFadeDeath_003Ed__9(int _003C_003E1__state)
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

	public override void UpdateColor(ZombieColor zombieColor = ZombieColor.Default)
	{
	}

	public override void DestoryZombie()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	[IteratorStateMachine(typeof(_003CFadeDeath_003Ed__9))]
	private IEnumerator FadeDeath()
	{
		return null;
	}
}
