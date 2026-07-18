using UnityEngine;

public class CactusFume : FumeShroom
{
	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override void AttackZombie()
	{
	}

	protected override void Attack(Zombie zombie)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	public override bool OnClicked(Mouse mouse)
	{
		return false;
	}
}
