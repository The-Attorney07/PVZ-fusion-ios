public class MoneyUmbrella : CornUmbrella
{
	public override void Block(Bullet bullet)
	{
	}

	protected override void BlockEffect(Zombie zombie)
	{
	}

	public override bool SuperSkill()
	{
		return false;
	}

	protected override void AnimSuperShoot()
	{
	}

	protected virtual void ConvertZombie(Zombie zombie, float goldRatio, float silverRatio)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}
}
