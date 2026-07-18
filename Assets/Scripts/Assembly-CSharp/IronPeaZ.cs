public class IronPeaZ : PeaShooterZ
{
	protected override int GetBulletDamage()
	{
		return 0;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void LoseHeadEvent()
	{
	}
}
