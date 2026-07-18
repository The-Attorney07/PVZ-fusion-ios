using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GoldGargantuar : Gargantuar
{
	[CompilerGenerated]
	private sealed class _003CBigger_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GoldGargantuar _003C_003E4__this;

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
		public _003CBigger_003Ed__13(int _003C_003E1__state)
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
	private sealed class _003CCheckDie_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GoldGargantuar _003C_003E4__this;

		private float _003Ctimer_003E5__2;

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
		public _003CCheckDie_003Ed__15(int _003C_003E1__state)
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

	private bool purified;

	private bool pardoded;

	private bool isBigger;

	private bool wudi;

	private readonly List<Zombie> zombies;

	private Coroutine bigger;

	protected override void SetWeapon()
	{
	}

	protected override void CrashPlant(Plant plant, bool crash)
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	private void PurifyDebuffs()
	{
	}

	private void StartBigger()
	{
	}

	private void EndABigger()
	{
	}

	[IteratorStateMachine(typeof(_003CBigger_003Ed__13))]
	private IEnumerator Bigger()
	{
		return null;
	}

	private void AnimRise()
	{
	}

	[IteratorStateMachine(typeof(_003CCheckDie_003Ed__15))]
	private IEnumerator CheckDie()
	{
		return null;
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void AnimCrash()
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetJalaed()
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void SetEmbered(bool ulti = false)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}
}
