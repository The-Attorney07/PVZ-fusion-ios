using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering;

public class Umbrellaleaf : Plant
{
	[CompilerGenerated]
	private sealed class _003CDelayBlock_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Bullet bullet;

		private float _003Ctime_003E5__2;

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
		public _003CDelayBlock_003Ed__7(int _003C_003E1__state)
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

	public SortingGroup _sortingGroup;

	public bool blocking;

	public Plant UmbrellaPot => null;

	protected override void Awake()
	{
	}

	public virtual void Block(Bullet bullet)
	{
	}

	public void BlockBungi(BungiZombie bungi)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayBlock_003Ed__7))]
	protected IEnumerator DelayBlock(Bullet bullet)
	{
		return null;
	}

	private void BlockStart()
	{
	}

	private void BlockOver()
	{
	}

	private void AllBlockOver()
	{
	}
}
