using UnityEngine;

public class MiniSnowMonster : Zombie
{
	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}
}
