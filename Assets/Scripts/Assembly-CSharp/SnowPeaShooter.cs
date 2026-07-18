public class SnowPeaShooter : PeaShooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}
}
