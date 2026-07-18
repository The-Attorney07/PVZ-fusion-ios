public class MoneyCorn : Cornpult
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override BulletType GetBulletType2()
	{
		return default(BulletType);
	}

	protected override void AnimSuperShoot()
	{
	}

	protected override void ShootZombie(Zombie zombie)
	{
	}

	private Zombie GetNearestZombie()
	{
		return null;
	}
}
