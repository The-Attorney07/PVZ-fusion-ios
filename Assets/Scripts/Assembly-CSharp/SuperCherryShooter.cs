public class SuperCherryShooter : Shooter
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
