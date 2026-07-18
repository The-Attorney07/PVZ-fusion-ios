using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ScaryPot : GridItem
{
	[CompilerGenerated]
	private sealed class _003CAllHit_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CAllHit_003Ed__9(int _003C_003E1__state)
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

	public PlantType thePlantType;

	public ZombieType theZombieType;

	private Animator anim;

	private bool hit;

	public SpriteRenderer iconSprite;

	public SpriteRenderer back;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Hitted()
	{
	}

	public void OnHitted()
	{
	}

	[IteratorStateMachine(typeof(_003CAllHit_003Ed__9))]
	private IEnumerator AllHit()
	{
		return null;
	}

	public void SetTheSprite(PlantType thePlantType)
	{
	}

	public void SetTheSprite(ZombieType theZombieType)
	{
	}

	private void SetSprite(Sprite sprite, float minX, float maxX, float minY, float maxY)
	{
	}
}
