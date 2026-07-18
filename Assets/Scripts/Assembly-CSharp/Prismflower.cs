using System.Collections.Generic;
using UnityEngine;

public class Prismflower : Attacker
{
	public GameObject prism;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected virtual void AttackOtherZombie(Zombie basicZombie, Vector2 center, int damage)
	{
	}

	protected GameObject CreateLine(Vector2 startPosition, Vector2 endPosition, float width = 0f, int row = 11)
	{
		return null;
	}

	private void AnimShoot()
	{
	}

	protected virtual void SearchZombieUpdate()
	{
	}

	protected List<Plant> GetOtherPrismflowers()
	{
		return null;
	}
}
