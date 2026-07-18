public class HypnoChomper : Chomper
{
	protected override void Start()
	{
	}

	protected override bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	protected override void Chomp(Zombie zombie)
	{
	}

	public override void BiteEvent()
	{
	}
}
