using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LegionZombie : Zombie
{
	[CompilerGenerated]
	private sealed class _003CDelayExplode_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LegionZombie _003C_003E4__this;

		private int _003Ci_003E5__2;

		private int _003Cj_003E5__3;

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
		public _003CDelayExplode_003Ed__21(int _003C_003E1__state)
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

	public ParticleSystem particle;

	public bool leader;

	private int startColumn;

	private int endColumn;

	private LegionZombie teammate;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	private bool CheckAllLegionFall()
	{
		return false;
	}

	protected override void AttributeEvent()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void SecondArmorFall()
	{
	}

	private void AnimQuickMove()
	{
	}

	private void AnimQuickMoveOver()
	{
	}

	private void AnimExplode()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayExplode_003Ed__21))]
	private IEnumerator DelayExplode()
	{
		return null;
	}
}
