using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FilterMenu : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMove_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FilterMenu _003C_003E4__this;

		public Vector2 targetPosition;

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
		public _003CMove_003Ed__6(int _003C_003E1__state)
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

	public GameObject rightButton;

	public GameObject leftButton;

	public Vector2 leftPosition;

	public Vector2 rightPostion;

	public void RightShow()
	{
	}

	public void LeftShow()
	{
	}

	[IteratorStateMachine(typeof(_003CMove_003Ed__6))]
	private IEnumerator Move(Vector2 targetPosition)
	{
		return null;
	}
}
