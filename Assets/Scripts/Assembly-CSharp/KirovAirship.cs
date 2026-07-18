using UnityEngine;

public class KirovAirship : Zombie
{
	protected bool existBomb;

	protected override void Awake()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	protected override void Start()
	{
	}

	protected virtual void PlayMachineSound()
	{
	}

	protected override void PositionUpdate()
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual void BombUpdate()
	{
	}

	protected virtual void CreateBomb()
	{
	}

	private void ReplaceBomb()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	private void CrashEvent()
	{
	}
}
