public class IceShroom : Plant
{
	private float ExplodeCountDown;

	protected override void Update()
	{
	}

	protected virtual void Explode()
	{
	}

	protected override bool OnCrash()
	{
		return false;
	}
}
