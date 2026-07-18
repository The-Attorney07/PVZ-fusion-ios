using UnityEngine;

public class UltimateGarlicSplit : Shooter
{
	protected override void Awake()
	{
	}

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

	protected override GameObject SearchZombie()
	{
		return null;
	}
}
