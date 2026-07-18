public class Bullet_iceTrack : Bullet
{
	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	protected override Zombie GetNearestZombie()
	{
		return null;
	}

	private Zombie GetNearestFreezedZombie()
	{
		return null;
	}
}
