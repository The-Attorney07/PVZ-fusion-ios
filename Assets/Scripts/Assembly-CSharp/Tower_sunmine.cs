using UnityEngine;

public class Tower_sunmine : TowerPlant
{
	public bool isAready;

	private GameObject nearestZombie;

	private float flashInterval;

	private float flashTime;

	private bool isActive;

	private bool explode;

	private float explodeRange;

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

	protected override void Update()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual bool PotatoSearchZombie(Zombie zombie)
	{
		return false;
	}

	private void DelayDie()
	{
	}

	public void AnimStartRise()
	{
	}

	public void AnimRiseOver()
	{
	}

	public void Explode()
	{
	}

	protected virtual void BombEffect()
	{
	}

	private void SetFlash()
	{
	}

	protected virtual GameObject GetNearestZombie()
	{
		return null;
	}
}
