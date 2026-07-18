using UnityEngine;

public class Driver_a : Zombie
{
	public GameObject smoke;

	protected override void Start()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void KillByCaltrop()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected void DieAndExplode()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected void DieParticle()
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}
}
