using UnityEngine;

public class CabbageBlover : Shooter
{
	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}
}
