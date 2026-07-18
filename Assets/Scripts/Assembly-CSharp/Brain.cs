using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class Brain : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFlashObject_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Material mt;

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
		public _003CFlashObject_003Ed__14(int _003C_003E1__state)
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

	public int theRow;

	public int theHealth;

	public Board board;

	public BrainManager brainManager;

	public EveManager eveManager;

	public TextMeshPro points;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Die()
	{
	}

	private void DieEvent()
	{
	}

	private void WinAction()
	{
	}

	private void ClearRow(int theRow)
	{
	}

	private void ClearAll()
	{
	}

	public void FlashOnce()
	{
	}

	[IteratorStateMachine(typeof(_003CFlashObject_003Ed__14))]
	private IEnumerator FlashObject(Material mt)
	{
		return null;
	}
}
