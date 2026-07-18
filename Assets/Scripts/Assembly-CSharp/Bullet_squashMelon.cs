using UnityEngine;

public class Bullet_squashMelon : Bullet
{
	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}

	protected virtual void ExtraEffect(GameObject obj)
	{
	}

	protected virtual void AttackZombies(Vector2 center, int row, int maxRow)
	{
	}
}
