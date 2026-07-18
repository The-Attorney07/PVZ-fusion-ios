using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Squash : Plant
{
	[CompilerGenerated]
	private sealed class _003CMoveToZombie_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Squash _003C_003E4__this;

		public Vector3 endPos;

		public float speed;

		private Vector3 _003CstartPos_003E5__2;

		private float _003CmoveTime_003E5__3;

		private float _003CelapsedTime_003E5__4;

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
		public _003CMoveToZombie_003Ed__17(int _003C_003E1__state)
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

	protected bool isJump;

	protected BoxCollider2D[] boxCols;

	protected float startTime;

	protected float endTime;

	protected Vector2 startJumpPos;

	protected Vector2 endPos;

	protected virtual Vector2 Range => default(Vector2);

	protected override void Start()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void UpdateZombieList()
	{
	}

	private void SquashUpdate()
	{
	}

	protected virtual void Sound()
	{
	}

	private Zombie GetNearestZombie()
	{
		return null;
	}

	protected virtual void ActionOnZombie(Zombie zombie)
	{
	}

	protected virtual void AttackZombie()
	{
	}

	private bool InWater()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CMoveToZombie_003Ed__17))]
	protected IEnumerator MoveToZombie(Vector3 endPos, float speed)
	{
		return null;
	}

	private void SetTransform(GameObject plant, Vector3 position)
	{
	}

	private float EaseInOut(float t)
	{
		return 0f;
	}

	protected virtual void AnimMove()
	{
	}
}
