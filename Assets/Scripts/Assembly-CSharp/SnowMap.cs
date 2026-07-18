using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SnowMap : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CBigSnow_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SnowMap _003C_003E4__this;

		private float _003Ctimer_003E5__2;

		private float _003CbaseTime_003E5__3;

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
		public _003CBigSnow_003Ed__13(int _003C_003E1__state)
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

	public static SnowMap Instance;

	public ParticleSystem particle;

	public bool bigSnow;

	public static bool baofengxue;

	private float timer;

	private Board board;

	private ParticleSystem.EmissionModule emission;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	public void HugeWave()
	{
	}

	public void QuickSnow()
	{
	}

	[IteratorStateMachine(typeof(_003CBigSnow_003Ed__13))]
	private IEnumerator BigSnow()
	{
		return null;
	}

	private void Remove(ref HashSet<Vector2Int> boxes)
	{
	}

	private void Freeze()
	{
	}
}
