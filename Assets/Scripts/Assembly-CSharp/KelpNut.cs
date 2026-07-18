using UnityEngine;

public class KelpNut : Plant
{
	public GameObject crack;

	public GameObject arm1;

	public GameObject arm2;

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void ReplaceSprite()
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}
}
