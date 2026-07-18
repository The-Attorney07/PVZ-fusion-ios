using UnityEngine;

public class DoomSniper : Shooter
{
	private int craze;

	private float crazeTimer;

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override void UpdateAttackCountDown()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
