using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CherryMagnet : Magnetshroom
{
	[CompilerGenerated]
	private sealed class _003CMoveObject_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CMoveObject_003Ed__17(int _003C_003E1__state)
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

	public Transform attrackCenter;

	public float gravitationalForce;

	private readonly float minDistance;

	private float timer;

	private Vector2 attackPosition;

	private int targetRow;

	private int attackCount;

	protected override Bucket SetItemUseable(GameObject obj)
	{
		return null;
	}

	protected override Bucket AttrackItem(GameObject item, int theRow)
	{
		return null;
	}

	private Vector2 GetCounterClockwiseVector(Vector2 originalVector, float angleDegrees)
	{
		return default(Vector2);
	}

	protected override void ChangeLayer()
	{
	}

	public override bool UseItem(BucketType type, Bucket bucket)
	{
		return false;
	}

	private Rigidbody2D SetAndGetRigidbody2D(GameObject obj)
	{
		return null;
	}

	private void TargetItemUpdate()
	{
	}

	protected override void Update()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void AttackUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveObject_003Ed__17))]
	protected override IEnumerator MoveObject(GameObject obj, Vector2 targetPosition, float duration)
	{
		return null;
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	private void SetBucketColor(Transform gameObject)
	{
	}
}
