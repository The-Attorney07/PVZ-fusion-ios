public class UltimateSunGatlingPuff : UltimateSnowGatlingPuff
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override Bullet Shoot2()
	{
		return null;
	}
}
