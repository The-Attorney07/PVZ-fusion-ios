using System.Collections.Generic;
using UnityEngine;

public class SuperChomper : Chomper
{
	public List<GameObject> changeSprites;

	private BulletType shootType;

	protected float timer;

	public override int LimDamage => 0;

	protected override void AttributeEvent()
	{
	}

	public override void ChomperSearchZombie(Collider2D collision = null)
	{
	}

	public override void BiteEvent()
	{
	}

	public virtual void AnimShoot()
	{
	}

	protected override void LimHealth()
	{
	}

	protected override void Update()
	{
	}

	protected virtual void DecreaseHealth()
	{
	}

	protected override void ReplaceSprite()
	{
	}

	protected virtual void Bite(Zombie zombie)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
