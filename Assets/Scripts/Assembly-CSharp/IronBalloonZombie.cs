using UnityEngine;

public class IronBalloonZombie : BalloonZombie
{
	public GameObject bucketNut;

	public GameObject Petals1;

	public GameObject Petals2;

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	public override void Fall()
	{
	}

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
