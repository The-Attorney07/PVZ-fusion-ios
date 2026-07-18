using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PrizeMgr : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLightOutT_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PrizeMgr _003C_003E4__this;

		private Vector3 _003CinitialScale_003E5__2;

		private Vector3 _003CtargetScale_003E5__3;

		private float _003Cspeed_003E5__4;

		private Color _003Ccol_003E5__5;

		private float _003Ct_003E5__6;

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
		public _003CLightOutT_003Ed__19(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CMoveAndScaleObject_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PrizeMgr _003C_003E4__this;

		private Vector3 _003CinitialPosition_003E5__2;

		private Vector3 _003CinitialScale_003E5__3;

		private Vector3 _003CtargetPosition_003E5__4;

		private Vector3 _003CtargetScale_003E5__5;

		private float _003CmoveSpeed_003E5__6;

		private float _003Ct_003E5__7;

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
		public _003CMoveAndScaleObject_003Ed__17(int _003C_003E1__state)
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

	protected readonly float horizontalSpeed;

	protected readonly float verticalSpeed;

	protected readonly float gravity;

	protected Vector2 velocity;

	protected Vector2 startPosition;

	protected bool isLand;

	protected bool isClicked;

	protected bool selectAdv;

	public bool fake;

	private void Start()
	{
	}

	protected virtual void Update()
	{
	}

	private void PostionUpdate()
	{
	}

	protected virtual void Click()
	{
	}

	public void Clicked()
	{
	}

	private void AdvantureSettings()
	{
	}

	public virtual void GoBack()
	{
	}

	private void EnterNextMenu(LevelType levelType, int levelNumber, Board.BoardTag boardTag)
	{
	}

	[IteratorStateMachine(typeof(_003CMoveAndScaleObject_003Ed__17))]
	protected IEnumerator MoveAndScaleObject()
	{
		return null;
	}

	private void RestartBoss2()
	{
	}

	[IteratorStateMachine(typeof(_003CLightOutT_003Ed__19))]
	protected IEnumerator LightOutT()
	{
		return null;
	}
}
