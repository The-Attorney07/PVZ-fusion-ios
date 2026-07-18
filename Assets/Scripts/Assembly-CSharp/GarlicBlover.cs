public class GarlicBlover : Blover
{
	protected override void BlowZombie()
	{
	}

	public override bool OnEat(Zombie zombie)
	{
		return false;
	}
}
