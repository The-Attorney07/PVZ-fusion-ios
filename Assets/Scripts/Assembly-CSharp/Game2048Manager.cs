using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Game2048Manager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveDownWithAnimation_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game2048Manager _003C_003E4__this;

		private bool _003Cmoved_003E5__2;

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
		public _003CMoveDownWithAnimation_003Ed__11(int _003C_003E1__state)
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
	private sealed class _003CMoveLeftWithAnimation_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game2048Manager _003C_003E4__this;

		private bool _003Cmoved_003E5__2;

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
		public _003CMoveLeftWithAnimation_003Ed__12(int _003C_003E1__state)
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
	private sealed class _003CMoveRightWithAnimation_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game2048Manager _003C_003E4__this;

		private bool _003Cmoved_003E5__2;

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
		public _003CMoveRightWithAnimation_003Ed__13(int _003C_003E1__state)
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
	private sealed class _003CMoveUpWithAnimation_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game2048Manager _003C_003E4__this;

		private bool _003Cmoved_003E5__2;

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
		public _003CMoveUpWithAnimation_003Ed__10(int _003C_003E1__state)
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

	public Board board;

	private int range;

	private bool over;

	private bool stop;

	private readonly float moveSpeed;

	private bool isAnimating;

	private List<Plant> movingPlants;

	private readonly List<PlantType> UpgradeRoute;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SetPlant()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveUpWithAnimation_003Ed__10))]
	private IEnumerator MoveUpWithAnimation()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveDownWithAnimation_003Ed__11))]
	private IEnumerator MoveDownWithAnimation()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveLeftWithAnimation_003Ed__12))]
	private IEnumerator MoveLeftWithAnimation()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveRightWithAnimation_003Ed__13))]
	private IEnumerator MoveRightWithAnimation()
	{
		return null;
	}

	private void MovePlantWithAnimation(Plant plant, int newCol, int newRow)
	{
	}

	private void PlantPositionUpdate()
	{
	}

	private Plant MixPlant(Plant plant1, Plant plant2)
	{
		return null;
	}

	private bool IsGameOver()
	{
		return false;
	}
}
