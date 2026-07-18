using UnityEngine;

public class UltimateStar : StarFruit
{
	public Transform star3;

	public GameObject star3Prefab;

	protected override bool OnStarUp()
	{
		return false;
	}

	private void AnimStarUpShoot()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void Update()
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void SetBullet(Transform _transform, BulletMoveWay theMovingWay)
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}
}
