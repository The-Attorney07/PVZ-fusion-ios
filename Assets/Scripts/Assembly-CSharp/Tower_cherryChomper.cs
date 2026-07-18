using UnityEngine;

public class Tower_cherryChomper : TowerPlant
{
	protected Vector2 pos;

	public float swallowMaxCountDown;

	protected bool canToChew;

	protected Vector2 range;

	protected Vector2 centerOffset;

	public override string GetUniqueText()
	{
		return null;
	}

	protected override bool Shootable()
	{
		return false;
	}

	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	protected override void Awake()
	{
	}

	protected virtual void SetAttackRange()
	{
	}

	protected override void Update()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected virtual void Swallow()
	{
	}

	public virtual void ChomperSearchZombie(Collider2D collision = null)
	{
	}

	protected new bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	protected override void FixedUpdate()
	{
	}

	public virtual void BiteEvent()
	{
	}

	protected virtual void Chomp(Zombie zombie)
	{
	}

	protected void ChompBack()
	{
	}

	public void ToChew()
	{
	}
}
