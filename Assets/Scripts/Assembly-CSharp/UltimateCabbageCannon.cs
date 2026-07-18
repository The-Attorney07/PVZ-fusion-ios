public class UltimateCabbageCannon : CabbageCannon
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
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
