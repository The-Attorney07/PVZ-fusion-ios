public class ScaredyDoom : ScaredyShroom
{
	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void ScaredEvent()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
