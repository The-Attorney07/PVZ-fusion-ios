public class UltiWaterGargantuar : DrownGargantuar
{
	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override Zombie AnimThrow()
	{
		return null;
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}
}
