using UnityEngine;

public class PeaShooterZ : Zombie
{
	public bool hypnoPea;

	public GameObject hypnoHead;

	public GameObject normalHead;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public virtual Bullet AnimShoot()
	{
		return null;
	}

	protected virtual BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected virtual int GetBulletDamage()
	{
		return 0;
	}
}
