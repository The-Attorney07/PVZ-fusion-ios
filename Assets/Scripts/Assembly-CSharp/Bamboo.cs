using UnityEngine;

public class Bamboo : Plant
{
	protected override void Start()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void ReplaceSprite()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual void CrashWithZombie(Zombie zombie, float x)
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}
}
