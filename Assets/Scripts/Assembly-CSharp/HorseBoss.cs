using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HorseBoss : Zombie
{
	private enum Skill
	{
		Charge = 0,
		Jump = 1,
		BigSummon = 2,
		FlagQi = 3
	}

	[CompilerGenerated]
	private sealed class _003CSmoothMoveCoroutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public Vector2 startPos;

		public Vector2 targetPos;

		public HorseBoss _003C_003E4__this;

		private float _003CelapsedTime_003E5__2;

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
		public _003CSmoothMoveCoroutine_003Ed__23(int _003C_003E1__state)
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

	public GameObject Qi;

	[SerializeField]
	private int restSummonCount;

	private Vector2 skillStartPosition;

	private readonly Queue<Vector2Int> jumpTargetQueue;

	private bool jumping;

	private int currentSkillIndex;

	private readonly List<Skill> skillQueue;

	private Coroutine move;

	private readonly List<ZombieType> SummonZombies;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	private void DefaultStatus()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void StartSkill()
	{
	}

	protected override void PositionUpdate()
	{
	}

	private void AnimCharge1()
	{
	}

	private void AnimCharge2()
	{
	}

	private void AnimFlag3()
	{
	}

	private void AnimChargeSound()
	{
	}

	private void AnimBigSummon()
	{
	}

	private void AnimJumpStart()
	{
	}

	private void SetJumpTargets()
	{
	}

	private Vector2 GetTargetPosition()
	{
		return default(Vector2);
	}

	[IteratorStateMachine(typeof(_003CSmoothMoveCoroutine_003Ed__23))]
	private IEnumerator SmoothMoveCoroutine(Vector2 startPos, Vector2 targetPos, float duration)
	{
		return null;
	}

	private void AnimJumpEnd()
	{
	}

	private void AnimFlagUp()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	private void AnimDestoryHorse()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	private void AnimRevive()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}
}
