using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPopupAnimation_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DamagePopup _003C_003E4__this;

		private Vector3 _003CoriginalScale_003E5__2;

		private Vector3 _003CtargetScale_003E5__3;

		private float _003Ctimer_003E5__4;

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
		public _003CPopupAnimation_003Ed__11(int _003C_003E1__state)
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

	[Header("动画设置")]
	public float moveSpeed;

	public float fadeDuration;

	public float scaleAmount;

	public float scaleDuration;

	private float timer;

	[Header("文本组件")]
	public TextMeshProUGUI textMesh;

	private Vector3 startPosition;

	private Color originalColor;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Setup(string value, bool isCritical, int size = 72)
	{
	}

	[IteratorStateMachine(typeof(_003CPopupAnimation_003Ed__11))]
	private IEnumerator PopupAnimation()
	{
		return null;
	}

	public static void SetPopUp(Board board, Vector2 position, string value, bool isCritical, int size)
	{
	}
}
