using UnityEngine;

public class TowerPlant : Plant
{
	public Towards towards;

	public TowerUpgradeType upgradeType;

	public float basicDamage;

	public float attackSpeed;

	public float attackTimer;

	public float attackInterval;

	public int Damage => 0;

	public BulletMoveWay TowardsMoveWay => default(BulletMoveWay);

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	public void SetTowards(Towards towards)
	{
	}

	protected override void Update()
	{
	}

	protected virtual void ShootUpdate()
	{
	}

	protected override bool Shootable()
	{
		return false;
	}

	protected virtual bool CheckGrave()
	{
		return false;
	}

	public virtual void Shoot()
	{
	}

	public void SetSpeed(float value)
	{
	}

	public virtual void AnimShoot()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected virtual bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	protected void AddDamage(float value)
	{
	}

	protected void AddSpeed(float value)
	{
	}

	public virtual void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	public virtual string GetUniqueText()
	{
		return null;
	}
}
