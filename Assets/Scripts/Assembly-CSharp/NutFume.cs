using System.Collections.Generic;
using UnityEngine;

public class NutFume : Shooter
{
	public List<GameObject> changes;

	protected override void ReplaceSprite()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override bool Shootable()
	{
		return false;
	}

	protected override void PlantShootUpdate()
	{
	}
}
