using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ZombieBall : Obstacle
{
	[CompilerGenerated]
	private sealed class _003CBigger_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ZombieBall _003C_003E4__this;

		private Vector2 _003Cscale_003E5__2;

		private Vector2 _003CtargetScale_003E5__3;

		private float _003Ctime_003E5__4;

		private float _003Cduring_003E5__5;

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
		public _003CBigger_003Ed__16(int _003C_003E1__state)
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

	private int bulletTime;

	private float timer;

	private Rigidbody2D rb;

	private Animator anim;

	private float Vx;

	public int dmg;

	public bool boss;

	public bool plant;

	protected override void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void ZombieBallEffect(Collider2D collision)
	{
	}

	public override void Die()
	{
	}

	public void StartBigger()
	{
	}

	[IteratorStateMachine(typeof(_003CBigger_003Ed__16))]
	private IEnumerator Bigger()
	{
		return null;
	}
}
