using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PinkOnion : Prismflower
{
	[CompilerGenerated]
	private sealed class _003CAttacking_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PinkOnion _003C_003E4__this;

		public Zombie targetZombie;

		public Vector2 center;

		public int damage;

		private float _003CholdTimer_003E5__2;

		private int _003Ccount_003E5__3;

		private Dictionary<Zombie, int> _003CattackCounts_003E5__4;

		private bool _003Cfind_003E5__5;

		private List<Zombie> _003Czombies_003E5__6;

		private List<Zombie> _003CunAttackedZombies_003E5__7;

		private List<Zombie> _003CleastAttackedZombies_003E5__8;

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
		public _003CAttacking_003Ed__7(int _003C_003E1__state)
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

	public GameObject electric;

	private bool main;

	protected override void Start()
	{
	}

	public void SetMain()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void SearchZombieUpdate()
	{
	}

	protected override void AttackOtherZombie(Zombie basicZombie, Vector2 center, int damage)
	{
	}

	[IteratorStateMachine(typeof(_003CAttacking_003Ed__7))]
	private IEnumerator Attacking(Zombie targetZombie, Vector2 center, int damage)
	{
		return null;
	}

	private void ApplyDamage(Zombie zombie, int damage)
	{
	}
}
