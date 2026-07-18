using UnityEngine;

public class WaterJackboxJumpZombie : Zombie
{
	public GameObject box;

	protected override void Awake()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}
}
