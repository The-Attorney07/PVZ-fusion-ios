using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FogMgr : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveObject_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FogMgr _003C_003E4__this;

		public Vector3 endPos;

		public float speed;

		private Vector3 _003CstartPos_003E5__2;

		private float _003CmoveTime_003E5__3;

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
		public _003CMoveObject_003Ed__20(int _003C_003E1__state)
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

	public static FogMgr Instance;

	private const float appearSpeed = 1f;

	private const float moveSpeed = 10f;

	private const float fadeSpeed = 20f;

	private readonly List<FogBlock> fogList;

	public float appearTime;

	private Coroutine coroutine1;

	private Coroutine coroutine2;

	private Coroutine coroutine3;

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}

	private void Update()
	{
	}

	private void Light()
	{
	}

	private bool InTorchRange(Plant p, FogBlock fog)
	{
		return false;
	}

	private bool InLanternRange(Plant p, FogBlock fog)
	{
		return false;
	}

	private void GetFog(GameObject obj)
	{
	}

	public void AppearFog(Vector3 pos)
	{
	}

	public void MoveFog(Vector3 pos)
	{
	}

	public void Blown()
	{
	}

	public void FadeFog(Vector3 pos)
	{
	}

	[IteratorStateMachine(typeof(_003CMoveObject_003Ed__20))]
	private IEnumerator MoveObject(Vector3 endPos, float speed)
	{
		return null;
	}

	private float EaseInOut(float t)
	{
		return 0f;
	}
}
