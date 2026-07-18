public class UltimateMelon : SuperMelon
{
	protected override void Awake()
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	protected override void UniqueEffect(Bullet bullet)
	{
	}

	private void ExtraShoot()
	{
	}

	private Plant GetUmbrella()
	{
		return null;
	}
}
