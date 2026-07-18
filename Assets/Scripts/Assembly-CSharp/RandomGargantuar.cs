public class RandomGargantuar : Gargantuar
{
	private bool summon;

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void FirstArmorFall()
	{
	}

	protected override bool Instead(int damage)
	{
		return false;
	}
}
