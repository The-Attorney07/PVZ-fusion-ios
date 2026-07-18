using UnityEngine;

public class BalloonZombie : Zombie
{
	protected bool fall;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	public virtual void Fall()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void PositionUpdate()
	{
	}
}
