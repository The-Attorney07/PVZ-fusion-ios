using UnityEngine;

public class CatapultZombie : Zombie
{
	protected bool shooting;

	protected Plant _target;

	[SerializeField]
	protected int basketballNum;

	protected virtual void AnimShoot()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void KillByCaltrop()
	{
	}

	protected void DieAndExplde()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void Update()
	{
	}

	protected virtual void CataUpdate()
	{
	}

	protected void SearchPlantUpdate()
	{
	}
}
