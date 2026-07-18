using UnityEngine;

public class Cactus : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}
}
