using UnityEngine;

public class Tower_waterCan : TowerPlant
{
	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public override void AnimShoot()
	{
	}

	protected override bool CheckGrave()
	{
		return false;
	}

	protected override bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
