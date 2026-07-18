public class ObsidianWallNut : WallNut
{
	public override int LimDamage => 0;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
