using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Magnetshroom : Plant
{
	[CompilerGenerated]
	private sealed class _003CMoveObject_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject obj;

		public float duration;

		public Vector2 targetPosition;

		private Vector2 _003CstartPosition_003E5__2;

		private float _003CelapsedTime_003E5__3;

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
		public _003CMoveObject_003Ed__16(int _003C_003E1__state)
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

	protected BucketType attrackType;

	public GameObject targetItem;

	protected float attrackRange;

	protected float attrackMaxTime;

	protected float rangeRow;

	protected LayerMask magnetLayer;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void MagnetUpdate()
	{
	}

	protected virtual void SearchZombieWithIron()
	{
	}

	protected virtual bool TryAttrackZombie(Zombie zombie)
	{
		return false;
	}

	protected virtual bool MoreAttrack(Zombie zombie)
	{
		return false;
	}

	protected virtual Bucket AttrackItem(GameObject item, int theRow)
	{
		return null;
	}

	protected virtual void ChangeLayer()
	{
	}

	protected virtual void MoveIronItem()
	{
	}

	protected virtual Bucket SetItemUseable(GameObject obj)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveObject_003Ed__16))]
	protected virtual IEnumerator MoveObject(GameObject obj, Vector2 targetPosition, float duration)
	{
		return null;
	}

	protected override void AttributeEvent()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
