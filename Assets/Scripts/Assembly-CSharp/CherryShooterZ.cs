public class CherryShooterZ : PeaShooterZ
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override int GetBulletDamage()
	{
		return 0;
	}
}
