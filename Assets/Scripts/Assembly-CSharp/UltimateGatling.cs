using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UltimateGatling : SuperCherryShooter
{
	[CompilerGenerated]
	private sealed class _003CShooting_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateGatling _003C_003E4__this;

		private Vector3 _003Cpos_003E5__2;

		private int _003Ci_003E5__3;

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
		public _003CShooting_003Ed__3(int _003C_003E1__state)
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

	protected override void UpdateAttackCountDown()
	{
	}

	protected override bool OnStarUp()
	{
		return false;
	}

	private void CheatShoot()
	{
	}

	[IteratorStateMachine(typeof(_003CShooting_003Ed__3))]
	private IEnumerator Shooting()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
