using UnityEngine;

public class SnowMonsterRider : Zombie
{
	protected override void Awake()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	private void CrashPlant(Plant plant)
	{
	}

	protected override Plant CrashEntity(Collider2D collision, bool inWater = false, float knockBack = 1f)
	{
		return null;
	}
}
