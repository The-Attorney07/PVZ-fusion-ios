using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Hamburger : Shooter
{
	[CompilerGenerated]
	private sealed class _003CSunBright_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Hamburger _003C_003E4__this;

		private float _003Ci_003E5__2;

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
		public _003CSunBright_003Ed__12(int _003C_003E1__state)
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

	public GameObject r1;

	public GameObject r2;

	public GameObject r3;

	public override void InitPlant()
	{
	}

	public override int GetMaxHealth(PlantType thePlantType)
	{
		return 0;
	}

	public bool AddStage(PlantType thePlantType)
	{
		return false;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	private void AnimShoot3()
	{
	}

	private void AnimShoot4()
	{
	}

	protected override void Update()
	{
	}

	public override void ProducerUpdate()
	{
	}

	[IteratorStateMachine(typeof(_003CSunBright_003Ed__12))]
	protected IEnumerator SunBright()
	{
		return null;
	}

	private void ProduceSun()
	{
	}
}
