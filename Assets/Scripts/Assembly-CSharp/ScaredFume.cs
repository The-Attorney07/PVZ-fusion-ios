using UnityEngine;

public class ScaredFume : Shooter
{
	private int shootType;

	protected override Bullet Shoot1()
	{
		return null;
	}

	public void AttackZombie()
	{
	}

	public void AnimShootFume()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}
}
