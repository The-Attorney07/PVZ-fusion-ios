using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Tanglekelp : Plant
{
	[CompilerGenerated]
	private sealed class _003CMoving_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Tanglekelp _003C_003E4__this;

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
		public _003CMoving_003Ed__11(int _003C_003E1__state)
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

	private Vector2 range;

	protected Transform grab;

	private Transform main;

	private SortingGroup grabSort;

	protected override void Awake()
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void GrabUpdate()
	{
	}

	protected virtual void Grab()
	{
	}

	protected virtual void GrabPrepare()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	[IteratorStateMachine(typeof(_003CMoving_003Ed__11))]
	protected virtual IEnumerator Moving()
	{
		return null;
	}

	protected void SetWaterSplat(Vector2 position, Vector2 scale)
	{
	}
}
