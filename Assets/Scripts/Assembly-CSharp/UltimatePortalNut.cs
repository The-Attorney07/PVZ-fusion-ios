public class UltimatePortalNut : PortalNut
{
	private float recoverTimer;

	private float restoreTimer;

	private int restoreCount;

	public override int LimDamage => 0;

	protected override void Revive()
	{
	}

	protected override void Update()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void DecreaseHealth(int value)
	{
	}
}
