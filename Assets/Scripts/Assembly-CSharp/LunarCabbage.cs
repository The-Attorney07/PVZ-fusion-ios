public class LunarCabbage : SolarCabbage
{
	protected override void UniqueEffect(Bullet bullet)
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void AttributeEvent()
	{
	}

	public override bool SuperSkill()
	{
		return false;
	}

	public static void CreateLunar(Board board)
	{
	}
}
