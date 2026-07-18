using UnityEngine;

public class MachineNutZombie : Zombie
{
	private enum MachineType
	{
		Default = 0,
		Red = 1,
		Blue = 2
	}

	private MachineType machineType;

	protected override void Start()
	{
	}

	protected virtual void InitType()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	public override void SetPoison(float time = 10f)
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

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}
}
