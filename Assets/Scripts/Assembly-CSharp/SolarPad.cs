using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class SolarPad : LilyPad
{
	[CompilerGenerated]
	private sealed class _003CBright_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SolarPad _003C_003E4__this;

		private float _003Ci_003E5__2;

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
		public _003CBright_003Ed__3(int _003C_003E1__state)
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

	private void Produce()
	{
	}

	protected override void Update()
	{
	}

	public override void ProducerUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CBright_003Ed__3))]
	protected IEnumerator Bright()
	{
		return null;
	}

	protected override void MixUpdate()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
