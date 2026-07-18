using UnityEngine;

public class WallNut : Plant
{
	public override void TakeDamage(int damage, int damageType = 0)
	{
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
