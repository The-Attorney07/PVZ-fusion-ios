using UnityEngine;

public class BoatImp : Zombie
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

	protected int GetZombieRow()
	{
		return 0;
	}

	protected virtual void AnimPop()
	{
	}

	private void AnimPopOver()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected virtual int GetReason(int reason)
	{
		return 0;
	}

	protected override void DieEvent(int reason = 0)
	{
	}
}
