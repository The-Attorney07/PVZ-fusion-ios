using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class MelonNut : WallNut
{
	[CompilerGenerated]
	private sealed class _003CGetTempShield_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MelonNut _003C_003E4__this;

		public int value;

		private int _003Cmax_003E5__2;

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
		public _003CGetTempShield_003Ed__4(int _003C_003E1__state)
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

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	protected virtual void SaveDamage(int damage)
	{
	}

	protected override void FixedUpdate()
	{
	}

	private void SearchUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CGetTempShield_003Ed__4))]
	private IEnumerator GetTempShield(int value)
	{
		return null;
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private Zombie GetTargetZombie()
	{
		return null;
	}

	protected virtual BulletType GetBulletType()
	{
		return default(BulletType);
	}

	private void AnimShoot()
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
