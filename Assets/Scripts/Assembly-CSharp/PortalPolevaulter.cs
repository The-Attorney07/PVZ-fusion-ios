using UnityEngine;

public class PortalPolevaulter : PolevaulterZombie
{
	protected override void FirstArmorBroken()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	public override void PlayJumpSound2()
	{
	}

	public override GameObject DropArmor()
	{
		return null;
	}

	protected override void LoseHeadEvent()
	{
	}
}
