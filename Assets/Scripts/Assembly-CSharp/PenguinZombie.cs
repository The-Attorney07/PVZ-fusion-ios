using UnityEngine;

public class PenguinZombie : Zombie
{
	protected override void OnFixedUpdate()
	{
	}

	protected override void ZombieUpdate()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void AnimCrash()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool fromFreeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}
}
