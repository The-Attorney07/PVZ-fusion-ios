using UnityEngine;

public class FumeShroom : Shooter
{
	protected float range;

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected virtual void AttackZombie()
	{
	}

	protected virtual void Attack(Zombie zombie)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
