using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class LanternPea : Shooter
{
	private class Target
	{
		public LineRenderer laser;

		public Zombie zombie;

		public Target(LanternPea plant)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CAttackZombie_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Target target;

		public LanternPea _003C_003E4__this;

		private Zombie _003Czombie_003E5__2;

		private LineRenderer _003Claser_003E5__3;

		private float _003CattackTimer_003E5__4;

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
		public _003CAttackZombie_003Ed__9(int _003C_003E1__state)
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
	private sealed class _003CChargePlant_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LanternPea _003C_003E4__this;

		public Plant plant;

		private float _003CattackTimer_003E5__2;

		private LineRenderer _003Claser_003E5__3;

		private int _003Cmax_003E5__4;

		private bool _003Cchao_003E5__5;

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
		public _003CChargePlant_003Ed__10(int _003C_003E1__state)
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

	public LineRenderer laserPrefab;

	private readonly List<Target> targets;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected virtual int TargetCount => 0;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void Update()
	{
	}

	private void StartShoot()
	{
	}

	protected virtual void ActionOnZombie(Zombie zombie, int damage)
	{
	}

	[IteratorStateMachine(typeof(_003CAttackZombie_003Ed__9))]
	private IEnumerator AttackZombie(Target target)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CChargePlant_003Ed__10))]
	private IEnumerator ChargePlant(Plant plant)
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	private bool HasAnyTarget()
	{
		return false;
	}

	private Zombie GetNearestAvailableZombie(Target currentTarget)
	{
		return null;
	}

	public override bool OnClicked(Mouse mouse)
	{
		return false;
	}

	private void EndShoot()
	{
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}

	protected override bool Shootable()
	{
		return false;
	}

	protected bool CheckPlant(Plant plant)
	{
		return false;
	}
}
