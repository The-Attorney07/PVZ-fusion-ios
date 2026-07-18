using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PreludeMusic : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPreludeOver_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PreludeMusic _003C_003E4__this;

		private float _003Ctime_003E5__2;

		private float _003CduringTime_003E5__3;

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
		public _003CPreludeOver_003Ed__3(int _003C_003E1__state)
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

	public AudioSource audioSource;

	private void Awake()
	{
	}

	public void OnActive(MusicType musicType)
	{
	}

	[IteratorStateMachine(typeof(_003CPreludeOver_003Ed__3))]
	private IEnumerator PreludeOver()
	{
		return null;
	}
}
