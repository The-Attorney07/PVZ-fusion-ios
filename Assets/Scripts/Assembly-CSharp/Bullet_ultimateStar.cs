public class Bullet_ultimateStar : Bullet_star
{
	public bool skin;

	public override void InitData()
	{
	}

	protected override void Update()
	{
	}

	protected override Zombie GetNearestZombie()
	{
		return null;
	}

	private bool TryGetAirProjectile(out AirProjectile airProjectile)
	{
		airProjectile = null;
		return false;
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
}
