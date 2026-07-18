public class Bullet_watercan : Bullet
{
	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	private bool SearchCan()
	{
		return false;
	}
}
