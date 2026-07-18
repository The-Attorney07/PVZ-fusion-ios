using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BlackMask : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowAndHide_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BlackMask _003C_003E4__this;

		public Action midAction;

		private float _003Ca_003E5__2;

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
		public _003CShowAndHide_003Ed__4(int _003C_003E1__state)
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

	public static BlackMask Instance;

	private SpriteRenderer r;

	private void Awake()
	{
	}

	public void Active(Action midAction)
	{
	}

	[IteratorStateMachine(typeof(_003CShowAndHide_003Ed__4))]
	private IEnumerator ShowAndHide(Action midAction)
	{
		return null;
	}
}
