public class Bullet_fireKelp : Bullet
{
	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	private void AttackOtherZombie(Zombie targetZombie)
	{
	}

	private bool AllowSputter(Zombie zombie)
	{
		return false;
	}
}
