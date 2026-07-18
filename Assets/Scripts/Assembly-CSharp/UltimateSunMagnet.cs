using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class UltimateSunMagnet : SunMagnetShroom
{
	[CompilerGenerated]
	private sealed class _003CSunRepair_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateSunMagnet _003C_003E4__this;

		private int _003Chealth_003E5__2;

		private int _003Ccount_003E5__3;

		private List<Plant>.Enumerator _003C_003E7__wrap3;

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
		public _003CSunRepair_003Ed__3(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	protected override void Update()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void AnimProduce()
	{
	}

	[IteratorStateMachine(typeof(_003CSunRepair_003Ed__3))]
	private IEnumerator SunRepair()
	{
		return null;
	}
}
