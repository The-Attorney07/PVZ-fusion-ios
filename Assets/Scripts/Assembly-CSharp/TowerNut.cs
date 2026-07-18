using UnityEngine;

public class TowerNut : TowerPlant
{
	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override bool Shootable()
	{
		return false;
	}

	protected override void ReplaceSprite()
	{
	}

	protected virtual void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void FixedUpdate()
	{
	}
}
