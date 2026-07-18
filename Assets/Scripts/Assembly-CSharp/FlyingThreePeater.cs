public class FlyingThreePeater : ThreePeater
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
