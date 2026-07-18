using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UltimateFume : IceDoomFume
{
	[CompilerGenerated]
	private sealed class _003CStarAttack_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateFume _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CStarAttack_003Ed__11(int _003C_003E1__state)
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

	public ParticleSystem particle2;

	private ParticleSystem.EmissionModule emission;

	private ParticleSystem.EmissionModule emission2;

	protected override void Awake()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	private void EnableParticle()
	{
	}

	private void DisableParticle()
	{
	}

	private void AttackZombie2()
	{
	}

	private void AttackZombie()
	{
	}

	[IteratorStateMachine(typeof(_003CStarAttack_003Ed__11))]
	private IEnumerator StarAttack()
	{
		return null;
	}

	protected override bool OnStarUp()
	{
		return false;
	}

	private void TrySetMindControl(Zombie zombie)
	{
	}

	private void SmallDoom(Zombie z)
	{
	}
}
