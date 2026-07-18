using System.Collections.Generic;
using UnityEngine;

public class UltimateHorse : Zombie
{
	private List<Plant> cursedPlants;

	private bool shootable;

	private float startRunTimer;

	private bool flaged;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void MoveUpdate()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void ClearCursed()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void AnimShoot()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	private void AnimFlagUp()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	private void AnimDestoryHorse()
	{
	}

	private void AnimRevive()
	{
	}

	protected override void DieEvent(int reason = 0)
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

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}
}
