public class SuperGargantuar : Gargantuar
{
	protected override void SetWeapon()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	protected override void AnimCrash()
	{
	}

	protected virtual void SetImps()
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override Zombie AnimThrow()
	{
		return null;
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void FirstArmorFall()
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	protected override int GetCols()
	{
		return 0;
	}
}
