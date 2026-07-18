using UnityEngine;

public class SubmarineZombie : Zombie
{
	private Vector3 startPos;

	protected override void Start()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix = false, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected override void Update()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void Die(int reason = 0)
	{
	}
}
