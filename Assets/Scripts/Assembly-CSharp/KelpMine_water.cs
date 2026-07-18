using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KelpMine_water : Tanglekelp
{
	[CompilerGenerated]
	private sealed class _003CFlashLight_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KelpMine_water _003C_003E4__this;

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
		public _003CFlashLight_003Ed__7(int _003C_003E1__state)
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

	public GameObject kelpLight;

	private float flashSpeed;

	private float flashTimer;

	protected override void FixedUpdate()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void LightUpdate()
	{
	}

	protected override void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CFlashLight_003Ed__7))]
	private IEnumerator FlashLight()
	{
		return null;
	}
}
