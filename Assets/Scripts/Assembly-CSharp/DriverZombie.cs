using UnityEngine;

public class DriverZombie : Zombie
{
	protected float startSpeed;

	protected float currentSpeed;

	protected override void Start()
	{
	}

	protected override void PositionUpdate()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	private void CreateIceRoad()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected void DieAndExplode()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void KillByCaltrop()
	{
	}
}
