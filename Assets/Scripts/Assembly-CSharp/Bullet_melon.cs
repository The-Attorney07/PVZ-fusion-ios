using UnityEngine;

public class Bullet_melon : Bullet_cabbage
{
	private static readonly Collider2D[] sharedCols;

	private static readonly Zombie[] zombies;

	public override void HitLand()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}

	protected virtual void AttackEffect(Zombie zombie, int dmg)
	{
	}

	public void AttackOtherZombie(Zombie targetZombie, MelonSputterType damageType)
	{
	}
}
