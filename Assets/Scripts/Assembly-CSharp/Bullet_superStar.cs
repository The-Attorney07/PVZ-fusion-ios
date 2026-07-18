public class Bullet_superStar : Bullet_star
{
	protected override void Update()
	{
	}

	public override void TrackUpdate()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	protected override bool NearestZombieCondition(Zombie zombie)
	{
		return false;
	}
}
