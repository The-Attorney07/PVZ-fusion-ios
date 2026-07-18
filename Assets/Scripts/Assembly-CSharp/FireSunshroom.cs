using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FireSunshroom : Producer
{
	[CompilerGenerated]
	private sealed class _003CGrow_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FireSunshroom _003C_003E4__this;

		private Vector3 _003CcurrentScale_003E5__2;

		private Vector3 _003CtargetScale_003E5__3;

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
		public _003CGrow_003Ed__5(int _003C_003E1__state)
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

	private float timer;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	protected override void AttributeEvent()
	{
	}

	[IteratorStateMachine(typeof(_003CGrow_003Ed__5))]
	private IEnumerator Grow()
	{
		return null;
	}

	protected override void ProduceSun()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
