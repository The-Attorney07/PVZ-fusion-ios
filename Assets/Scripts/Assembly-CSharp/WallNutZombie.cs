public class WallNutZombie : ArmorZombie
{
	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}
}
