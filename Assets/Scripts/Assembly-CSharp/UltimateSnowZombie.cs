using System.Collections.Generic;
using UnityEngine;

public class UltimateSnowZombie : Zombie
{
	public List<Transform> shoots;

	public GameObject bigSnowBall;

	public bool boss;

	private float bossTimer;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void MoveUpdate()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private Plant SearchPlant()
	{
		return null;
	}

	private void AnimShoot1()
	{
	}

	private void AnimShoot2()
	{
	}

	private void AnimGetSword()
	{
	}

	private void AnimShoot3()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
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

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}
}
