using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PetSnowBoss : MiniPet
{
	[CompilerGenerated]
	private sealed class _003CShoot_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PetSnowBoss _003C_003E4__this;

		private GameObject _003Cobj_003E5__2;

		private bool _003Csnow_003E5__3;

		private int _003Ci_003E5__4;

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
		public _003CShoot_003Ed__11(int _003C_003E1__state)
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

	public ParticleSystem particle;

	public GameObject preShootPrefab;

	private Bullet lastBullet;

	private int coldCount;

	private int freezeCount;

	public override float Damage
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	protected override void AttackReady(bool moveOver)
	{
	}

	protected override void SetTarget()
	{
	}

	protected override void AnimAttack()
	{
	}

	[IteratorStateMachine(typeof(_003CShoot_003Ed__11))]
	private IEnumerator Shoot()
	{
		return null;
	}
}
