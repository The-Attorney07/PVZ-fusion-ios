using UnityEngine;

public class CabbageCannon : Thrower
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected Vector2 GetPositon(Vector2 v)
	{
		return default(Vector2);
	}

	protected override Zombie ThrowerSearchZombie()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
