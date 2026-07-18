using UnityEngine;

public class Thrower : Shooter
{
	protected Vector2 firstPostion;

	protected float flightTime;

	protected float firstTime;

	protected override void Awake()
	{
	}

	protected virtual void SetShoot()
	{
	}

	protected virtual bool CheckRange(Zombie zombie)
	{
		return false;
	}

	protected virtual Zombie ThrowerSearchZombie()
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}

	public static bool ThrowSearchZombie(Zombie zombie)
	{
		return false;
	}

	protected virtual void ShootZombie(Zombie zombie)
	{
	}

	protected (float[], Plant) FindUmbrella(Vector2 v)
	{
		return default((float[], Plant));
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected void MelonShoot()
	{
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	protected virtual void UniqueEffect(Bullet bullet)
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected virtual BulletType GetBulletType2()
	{
		return default(BulletType);
	}

	protected Vector2 GetZombiePosition(Zombie zombie)
	{
		return default(Vector2);
	}
}
