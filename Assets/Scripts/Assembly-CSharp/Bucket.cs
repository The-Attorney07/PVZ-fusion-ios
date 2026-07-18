using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Bucket : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFlash_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Bucket _003C_003E4__this;

		private Color _003Ccolor_003E5__2;

		private bool _003Cdecrease_003E5__3;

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
		public _003CFlash_003Ed__15(int _003C_003E1__state)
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

	public bool isLand;

	public bool disappear;

	public BucketType theBucketType;

	protected Mouse m;

	public float existTime;

	protected float gravity;

	private Vector2 velocity;

	public Vector2 startPosition;

	private bool isFlash;

	private readonly float verticalSpeed;

	public Magnetshroom magnetShroom;

	public static readonly Dictionary<(PlantType, BucketType), PlantType> Recipes;

	protected virtual void Start()
	{
	}

	public void PutDown()
	{
	}

	protected virtual void Update()
	{
	}

	private void Die()
	{
	}

	[IteratorStateMachine(typeof(_003CFlash_003Ed__15))]
	private IEnumerator Flash()
	{
		return null;
	}

	protected void PositionUpdate()
	{
	}

	public virtual void Pick()
	{
	}

	public virtual void Use()
	{
	}
}
