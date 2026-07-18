using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ZombieBoss : Zombie
{
	public enum BossStatus
	{
		enter = 0,
		idle = 1,
		spawn = 2,
		foot = 3,
		rv = 4,
		head_enter = 5,
		head_idle = 6,
		head_leave = 7,
		bungi = 8
	}

	[CompilerGenerated]
	private sealed class _003CColoredEye_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ZombieBoss _003C_003E4__this;

		public Color color;

		private Color _003CcurrentColor_003E5__2;

		private float _003Ctime_003E5__3;

		private float _003Cduring_003E5__4;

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
		public _003CColoredEye_003Ed__35(int _003C_003E1__state)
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

	public int targetRow;

	public int targetColumn;

	public int ballType;

	public int summonCount;

	public int spawnCount;

	public int summonBallCount;

	public float summonTime;

	public float ballCountDown;

	public bool ball;

	public Animator animDriver;

	public Animator animRV;

	public Transform ballPosition;

	public Transform spawnPosition;

	public SpriteRenderer eye;

	public BossStatus bossStatus;

	public GameObject head;

	public GameObject thumb;

	public GameObject jaw;

	public GameObject hand;

	public GameObject foot_inner;

	public GameObject foot_outter;

	public GameObject eyes;

	protected override void Start()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	private void BossUpdate()
	{
	}

	private void SpawnUpdate()
	{
	}

	private void HeadUpdate()
	{
	}

	public void Skill()
	{
	}

	protected virtual void SetBungi(int theColumn)
	{
	}

	private void AnimBungi()
	{
	}

	private void RvPositionUpdate(int theColumn, int theRow)
	{
	}

	private void FootCrash(int row)
	{
	}

	private void RemoveDeBuff()
	{
	}

	[IteratorStateMachine(typeof(_003CColoredEye_003Ed__35))]
	public IEnumerator ColoredEye(Color color)
	{
		return null;
	}

	private void MachineSound2()
	{
	}

	private void AnimSpawn()
	{
	}

	private void AnimPutBall()
	{
	}

	protected virtual void AnimRv()
	{
	}

	private void AnimCrash()
	{
	}

	private ZombieType GetZombieType()
	{
		return default(ZombieType);
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	private void AnimFootSound()
	{
	}

	private void DieExplode()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	private void DriverDie()
	{
	}

	private void DieAnimOver()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void RealKnockBack(float x)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}
}
