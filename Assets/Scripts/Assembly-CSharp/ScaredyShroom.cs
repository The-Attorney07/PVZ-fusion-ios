public class ScaredyShroom : Shooter
{
	protected override void FixedUpdate()
	{
	}

	protected virtual void GetNearZombies()
	{
	}

	protected virtual void ScaredEvent()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override bool Shootable()
	{
		return false;
	}
}
