using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UltimateSwordZombie : Zombie
{
	[CompilerGenerated]
	private sealed class _003CExploding_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UltimateSwordZombie _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CExploding_003Ed__14(int _003C_003E1__state)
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

	private bool wudi;

	public GameObject hammerPrefab;

	public GameObject glovePrefab;

	public GameObject shovelPrefab;

	public Transform center1;

	private readonly List<PlantType> shovelPlants;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimHammer()
	{
	}

	private void UseHammer()
	{
	}

	private void UseGlove()
	{
	}

	private void UseShovel()
	{
	}

	protected override void Start()
	{
	}

	private void Explode()
	{
	}

	[IteratorStateMachine(typeof(_003CExploding_003Ed__14))]
	private IEnumerator Exploding()
	{
		return null;
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void Update()
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void RealKnockBack(float x)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}
}
