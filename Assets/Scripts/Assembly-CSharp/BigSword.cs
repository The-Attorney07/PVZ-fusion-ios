using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class BigSword : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CEnumerator_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BigSword _003C_003E4__this;

		private float _003Ctimer_003E5__2;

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
		public _003CEnumerator_003Ed__12(int _003C_003E1__state)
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

	[SerializeField]
	private Vector2 targetPosition;

	[SerializeField]
	private bool land;

	private float moveSpeed;

	private float existTimer;

	public Plant plant;

	public Action<Vector2> action;

	private SpriteRenderer r;

	private SortingGroup sortingGroup;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void AttackZombies()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerator_003Ed__12))]
	private IEnumerator Enumerator()
	{
		return null;
	}
}
