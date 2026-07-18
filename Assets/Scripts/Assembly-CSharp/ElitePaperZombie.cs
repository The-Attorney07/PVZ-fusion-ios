using UnityEngine;

public class ElitePaperZombie : PaperZombie
{
	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}
}
