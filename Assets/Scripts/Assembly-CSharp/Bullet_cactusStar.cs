public class Bullet_cactusStar : Bullet_star
{
	protected override Zombie GetNearestZombie()
	{
		return null;
	}

	protected override void Update()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}
}
