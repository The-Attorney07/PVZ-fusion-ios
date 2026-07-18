using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LavaEnvironment : IBoardEnvironment
{
	[CompilerGenerated]
	private sealed class _003CLavaExplode_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LavaEnvironment _003C_003E4__this;

		private float _003CcenterX_003E5__2;

		private float _003CcenterY_003E5__3;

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
		public _003CLavaExplode_003Ed__13(int _003C_003E1__state)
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

	private float lavaTimer;

	private float explodeTimer;

	private readonly Board board;

	private readonly List<BoardGrid> lavaGrid;

	private readonly HashSet<int> lavaRows;

	private BoardGrid explodeGrid;

	private LayerMask zombieLayer;

	private Coroutine explodeCoroutine;

	private readonly int normalDamage;

	private readonly int explodeDamage;

	public LavaEnvironment(Board board)
	{
	}

	public void OnUpdate()
	{
	}

	private void ExplodeUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CLavaExplode_003Ed__13))]
	private IEnumerator LavaExplode()
	{
		return null;
	}

	private void DamageUpdate()
	{
	}

	private bool CheckPlant(Plant plant)
	{
		return false;
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	public void OnFreeze()
	{
	}

	public void OnFire(int row)
	{
	}
}
