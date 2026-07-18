using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class UltimateChomper : SuperChomper
{
	[CompilerGenerated]
	private sealed class _003CShooting2_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateChomper _003C_003E4__this;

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
		public _003CShooting2_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CShooting_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateChomper _003C_003E4__this;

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
		public _003CShooting_003Ed__14(int _003C_003E1__state)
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

	public bool eatRecover;

	private bool chomperUndead;

	private float undeadTimer;

	private float undeadCD;

	private TextMeshPro killingText;

	private TextMeshPro killingTextShadow;

	private bool Legendary => false;

	protected override void DecreaseHealth()
	{
	}

	public override void Recover(float health, DamageType damageType = DamageType.Default, bool particle = true)
	{
	}

	protected override void LimHealth()
	{
	}

	public override void BiteEvent()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void AnimShoot()
	{
	}

	protected override bool OnStarUp()
	{
		return false;
	}

	private void CheatShoot()
	{
	}

	[IteratorStateMachine(typeof(_003CShooting_003Ed__14))]
	private IEnumerator Shooting()
	{
		return null;
	}

	private void SuperShoot()
	{
	}

	[IteratorStateMachine(typeof(_003CShooting2_003Ed__16))]
	private IEnumerator Shooting2()
	{
		return null;
	}

	protected override void Bite(Zombie zombie)
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
