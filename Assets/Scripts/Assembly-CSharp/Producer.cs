using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class Producer : Plant
{
	[CompilerGenerated]
	private sealed class _003CSunBright_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Producer _003C_003E4__this;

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
		public _003CSunBright_003Ed__2(int _003C_003E1__state)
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

	protected override void Update()
	{
	}

	public override void ProducerUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CSunBright_003Ed__2))]
	protected virtual IEnumerator SunBright()
	{
		return null;
	}

	protected virtual void ProduceSun()
	{
	}

	protected virtual void ProduceSunWithNoSound()
	{
	}
}
