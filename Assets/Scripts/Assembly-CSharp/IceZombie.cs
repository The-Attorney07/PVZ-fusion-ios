using UnityEngine;

public class IceZombie : Zombie
{
	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}
}
