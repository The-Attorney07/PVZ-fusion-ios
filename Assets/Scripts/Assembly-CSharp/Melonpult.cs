public class Melonpult : Thrower
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}
}
