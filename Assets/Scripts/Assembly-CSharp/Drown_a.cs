using UnityEngine;

public class Drown_a : Zombie
{
	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected DrownProjectile GetDrownWeapon()
	{
		return null;
	}

	protected virtual void AnimThrow()
	{
	}

	public static bool CheckPlant(Plant plant)
	{
		return false;
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}
}
