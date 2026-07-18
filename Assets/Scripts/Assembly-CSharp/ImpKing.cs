using UnityEngine;

public class ImpKing : ImpZombie
{
	public override void BeSmall(float scale = 0.5f)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void OverRangeDie()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void Land()
	{
	}
}
