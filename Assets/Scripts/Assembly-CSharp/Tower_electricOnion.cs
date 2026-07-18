using System.Collections.Generic;
using UnityEngine;

public class Tower_electricOnion : TowerPlant
{
	public GameObject prism;

	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	protected override bool Shootable()
	{
		return false;
	}

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AttackOtherZombie(Zombie basicZombie, Vector2 center, int damage)
	{
	}

	private GameObject CreateLine(Vector2 startPosition, Vector2 endPosition, float width = 0f)
	{
		return null;
	}

	public override void AnimShoot()
	{
	}

	private void SearchZombieUpdate()
	{
	}

	private List<Plant> GetOtherPrismflowers()
	{
		return null;
	}
}
