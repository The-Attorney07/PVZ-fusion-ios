public class CornBlover : CabbageBlover
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
