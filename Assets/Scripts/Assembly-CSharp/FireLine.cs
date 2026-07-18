using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FireLine : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFading_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FireLine _003C_003E4__this;

		private List<GameObject>.Enumerator _003C_003E7__wrap1;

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
		public _003CFading_003Ed__9(int _003C_003E1__state)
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

	private float fadeTime;

	private readonly List<GameObject> fireArray;

	private readonly float speed;

	public int theFireRow;

	public bool auto;

	public void InitFireLine()
	{
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public void Fade()
	{
	}

	[IteratorStateMachine(typeof(_003CFading_003Ed__9))]
	private IEnumerator Fading()
	{
		return null;
	}

	private void Die()
	{
	}
}
