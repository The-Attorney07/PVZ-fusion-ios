using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SuperLevatation : Zombie
{
	[CompilerGenerated]
	private sealed class _003CLaserFade_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LineRenderer lineRenderer;

		public SuperLevatation _003C_003E4__this;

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
		public _003CLaserFade_003Ed__6(int _003C_003E1__state)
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

	public GameObject LinePrefab;

	public ParticleSystem attrackParticle;

	private LineRenderer lineRenderer;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimShoot()
	{
	}

	[IteratorStateMachine(typeof(_003CLaserFade_003Ed__6))]
	private IEnumerator LaserFade(LineRenderer lineRenderer)
	{
		return null;
	}

	protected override void Update()
	{
	}

	protected override void FixedUpdate()
	{
	}

	private Plant GetPlant()
	{
		return null;
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void DestoryZombie()
	{
	}
}
