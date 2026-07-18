public class NutShooter : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void ReplaceSprite()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
