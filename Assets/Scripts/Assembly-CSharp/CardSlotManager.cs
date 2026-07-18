using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public class CardSlotManager
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMoveCardAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CardUI card;

		public CardSlotManager _003C_003E4__this;

		public bool quick;

		private CancellationTokenSource _003Ccts_003E5__2;

		private RectTransform _003Crect_003E5__3;

		private Vector3 _003Ctarget_003E5__4;

		private Vector3 _003CstartPosition_003E5__5;

		private float _003Cduration_003E5__6;

		private float _003Celapsed_003E5__7;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMoveCardToTargetAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CardUI card;

		public CardSlotManager _003C_003E4__this;

		public bool quick;

		private CancellationTokenSource _003Ccts_003E5__2;

		private RectTransform _003Crect_003E5__3;

		private Vector3 _003Ctarget_003E5__4;

		private Vector3 _003CstartPosition_003E5__5;

		private float _003Cduration_003E5__6;

		private float _003Celapsed_003E5__7;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public const int MaxSlotCount = 14;

	public const int DefaultMaxCardCount = 14;

	public const float DefaultMoveDuration = 0.1f;

	private readonly CardUI[] _cardOnBank;

	private readonly GameObject[] _slotPositions;

	private readonly int _maxCardCount;

	private readonly Dictionary<CardUI, CancellationTokenSource> _movingCards;

	public IReadOnlyList<CardUI> Cards => null;

	public bool IsFull => false;

	public int ActiveCardCount => 0;

	public int MaxCardCount => 0;

	public int TotalSlots => 0;

	public CardSlotManager(GameObject[] slotPositions, int maxCardCount = 14)
	{
	}

	public bool AddCard(CardUI card, bool quick = false)
	{
		return false;
	}

	public bool RemoveCard(CardUI card, bool quick = false)
	{
		return false;
	}

	public bool ContainsCard(CardUI card)
	{
		return false;
	}

	public CardUI GetCardAtIndex(int index)
	{
		return null;
	}

	public int GetCardIndex(CardUI card)
	{
		return 0;
	}

	public void ClearAll()
	{
	}

	public void CancelCardMovement(CardUI card)
	{
	}

	public void MoveCardToTarget(CardUI card, bool quick = false)
	{
	}

	[AsyncStateMachine(typeof(_003CMoveCardAsync_003Ed__26))]
	private UniTaskVoid MoveCardAsync(CardUI card, bool quick)
	{
		return default(UniTaskVoid);
	}

	[AsyncStateMachine(typeof(_003CMoveCardToTargetAsync_003Ed__27))]
	private UniTaskVoid MoveCardToTargetAsync(CardUI card, bool quick)
	{
		return default(UniTaskVoid);
	}

	private void ShiftCardsForward(int fromIndex)
	{
	}

	private List<CardUI> GetActiveCards()
	{
		return null;
	}

	private void HandleExtraCardSibling(CardUI card)
	{
	}
}
