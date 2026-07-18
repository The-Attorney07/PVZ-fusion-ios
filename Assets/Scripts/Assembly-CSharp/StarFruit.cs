using UnityEngine;

public class StarFruit : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay)
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}
}
