using UnityEngine;

public class Chomper : Attacker
{
	public float swallowMaxCountDown;

	protected bool canToChew;

	protected Vector2 range;

	protected Vector2 centerOffset;

	protected Vector2 Pos => default(Vector2);

	protected override void Start()
	{
	}

	protected override void UpgradeEvent(int theCurrentLevel)
	{
	}

	protected virtual void SetAttackRange()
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

	protected virtual bool CheckZombie(Zombie zombie)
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

	protected virtual void ChompBack()
	{
	}

	public void ToChew()
	{
	}

	private void OnDrawGizmos()
	{
	}
}
