public class SuperMachineNut : WallNut
{
	private Zombie landSubmarine;

	private int maxCount;

	public override int LimDamage => 0;

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	public override void ModifyHealth(PlantHealthAdder index, float value, bool add = false)
	{
	}

	public void Summon()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override void Recover(float health, DamageType damageType = DamageType.Default, bool particle = true)
	{
	}

	protected override void LimHealth()
	{
	}
}
