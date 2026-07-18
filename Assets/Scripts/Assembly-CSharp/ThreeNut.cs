public class ThreeNut : Shooter
{
	private CrackStatus crack;

	protected override Bullet Shoot1()
	{
		return null;
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void ReplaceSprite()
	{
	}

	public override void Recover(float health, DamageType damageType = DamageType.Default, bool particle = true)
	{
	}
}
