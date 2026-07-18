public class FootballDrown : DrownZombie
{
	protected override void LoseHeadEvent()
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}
}
