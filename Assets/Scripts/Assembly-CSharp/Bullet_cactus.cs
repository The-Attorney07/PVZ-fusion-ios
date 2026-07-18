using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Bullet_cactus : Bullet_pierce
{
	[CompilerGenerated]
	private sealed class _003CRotateTowardsTarget_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Bullet_cactus _003C_003E4__this;

		private float _003CrotationSpeed_003E5__2;

		private float _003CsmoothTime_003E5__3;

		private Quaternion _003CstartRotation_003E5__4;

		private Quaternion _003CtargetRotation_003E5__5;

		private float _003CelapsedTime_003E5__6;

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
		public _003CRotateTowardsTarget_003Ed__3(int _003C_003E1__state)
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

	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	public override void InitData()
	{
	}

	[IteratorStateMachine(typeof(_003CRotateTowardsTarget_003Ed__3))]
	private IEnumerator RotateTowardsTarget()
	{
		return null;
	}

	protected override void SetPenetrationTime()
	{
	}
}
