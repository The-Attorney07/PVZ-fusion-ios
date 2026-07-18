public class UltimateMachineNutZombie : SuperMachineNutZombie
{
	protected override void Start()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override bool Instead(int damage)
	{
		return false;
	}
}
