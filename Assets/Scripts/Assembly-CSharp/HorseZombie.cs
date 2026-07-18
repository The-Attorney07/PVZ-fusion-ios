using UnityEngine;

public class HorseZombie : Zombie
{
	public SuperHorse superHorse;

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}
}
