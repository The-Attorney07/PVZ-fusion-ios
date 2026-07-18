public class CabbageMelon : Cabbage
{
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
}
