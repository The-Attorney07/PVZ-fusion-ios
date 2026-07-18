using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Synergy_寰宇 : BaseSynergyData
{
	[CompilerGenerated]
	private sealed class _003CStar_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int addCount;

		public float starDamage;

		public Synergy_寰宇 _003C_003E4__this;

		public float plantDamage;

		private float _003Ctimer_003E5__2;

		private int _003Ccurrent_003E5__3;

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
		public _003CStar_003Ed__5(int _003C_003E1__state)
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

	private Coroutine coroutine;

	public override SynergyType GetSynergyType()
	{
		return default(SynergyType);
	}

	public override List<SynergyLevelData> GetAllData()
	{
		return null;
	}

	public override void OnBoardStart(Board board)
	{
	}

	public override void OnBoardEnd(Board board)
	{
	}

	[IteratorStateMachine(typeof(_003CStar_003Ed__5))]
	private IEnumerator Star(float starDamage, float plantDamage, int addCount)
	{
		return null;
	}
}
