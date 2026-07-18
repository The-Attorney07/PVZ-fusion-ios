public class MelonCannon : CobCannon
{
	protected override void AnimShoot()
	{
	}

	protected virtual BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void AttributeEvent()
	{
	}
}
