using UnityEngine;

public class BucketNutZ : WallNutZombie
{
	protected override void FirstArmorBroken()
	{
	}

	protected override void LoseHeadEvent()
	{
	}

	public override GameObject DropArmor()
	{
		return null;
	}
}
