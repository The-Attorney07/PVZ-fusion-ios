using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class IceCabbage : Cabbage
{
	[CompilerGenerated]
	private sealed class _003CIFastShoot_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IceCabbage _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private float _003Cspeed_003E5__3;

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
		public _003CIFastShoot_003Ed__3(int _003C_003E1__state)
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

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void UniqueEffect(Bullet bullet)
	{
	}

	public void FastShoot()
	{
	}

	[IteratorStateMachine(typeof(_003CIFastShoot_003Ed__3))]
	private IEnumerator IFastShoot()
	{
		return null;
	}
}
