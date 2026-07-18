using System.Collections.Generic;

public class DoomCactus : UltimateCactus
{
	private readonly List<bool> bools;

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

	private void InitBool()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}
}
