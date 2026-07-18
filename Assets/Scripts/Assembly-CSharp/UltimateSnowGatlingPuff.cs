public class UltimateSnowGatlingPuff : Shooter
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	private bool CheckBuff()
	{
		return false;
	}
}
