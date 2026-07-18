using UnityEngine;

public class IronGargantuar : Zombie
{
	public void LoseIronHead()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void DestoryZombie()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void SetMindControl(int level = 0)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
	{
	}

	public override void SetJalaed()
	{
	}

	public override void SetEmbered(bool ulti = false)
	{
	}
}
