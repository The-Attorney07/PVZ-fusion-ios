using UnityEngine;

public class ThreePeater : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	private void ShootUpper(float X, float Y, int row)
	{
	}

	private void ShootLower(float X, float Y, int row)
	{
	}

	private void ExtraBullet()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}
}
