using UnityEngine;

public class MoneyZombie : Zombie
{
	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void Update()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void PositionUpdate()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}
}
