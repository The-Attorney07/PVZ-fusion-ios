using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AutoCessAnim : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveObject_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RectTransform rectTransform;

		public Vector2 targetPosition;

		private Vector2 _003CstartPosition_003E5__2;

		private float _003Cduration_003E5__3;

		private float _003CelapsedTime_003E5__4;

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
		public _003CMoveObject_003Ed__2(int _003C_003E1__state)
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

	public void HideCardBank()
	{
	}

	public void ShowCardBank()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveObject_003Ed__2))]
	public IEnumerator MoveObject(RectTransform rectTransform, Vector2 targetPosition)
	{
		return null;
	}
}
