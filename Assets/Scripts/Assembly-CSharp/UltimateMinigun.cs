public class UltimateMinigun : Shooter
{
	protected override bool Shootable()
	{
		return false;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
