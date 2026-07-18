using UnityEngine;

public class Tower_iceGloom : TowerPlant
{
	private float slowTimer;

	private int freezeLevel;

	public override string GetUniqueText()
	{
		return null;
	}

	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	private void AttackZombie()
	{
	}

	public override void AnimShoot()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}
}
