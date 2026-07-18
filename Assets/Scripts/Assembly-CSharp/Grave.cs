using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Grave : GridItem
{
	[CompilerGenerated]
	private sealed class _003CMoveAndSummonZombie_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Grave _003C_003E4__this;

		private ZombieType _003CzombieType_003E5__2;

		private GameObject _003Czombie_003E5__3;

		private float _003Cy_003E5__4;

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
		public _003CMoveAndSummonZombie_003Ed__10(int _003C_003E1__state)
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

	public GraveType graveType;

	public float health;

	[SerializeReference]
	private IEffect ability;

	private bool dying;

	private void Start()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public void TakeDamage(int value)
	{
	}

	public override void Die()
	{
	}

	private void FixedUpdate()
	{
	}

	public void SetZombie()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveAndSummonZombie_003Ed__10))]
	private IEnumerator MoveAndSummonZombie()
	{
		return null;
	}

	protected override void DieEvent()
	{
	}
}
