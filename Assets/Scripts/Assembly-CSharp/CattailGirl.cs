using UnityEngine;

public class CattailGirl : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
