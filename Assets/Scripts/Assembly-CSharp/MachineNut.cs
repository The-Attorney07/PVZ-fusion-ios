public class MachineNut : WallNut
{
	private int machineType;

	public override int LimDamage => 0;

	public void TurnStatus(int type)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	protected override void LimHealth()
	{
	}
}
