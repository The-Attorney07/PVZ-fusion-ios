public class SuperThreePeater : ThreePeater
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
