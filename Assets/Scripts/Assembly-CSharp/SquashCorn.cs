using UnityEngine;

public class SquashCorn : Cornpult
{
	public GameObject butter;

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override BulletType GetBulletType2()
	{
		return default(BulletType);
	}

	protected override void PlantShootUpdate()
	{
	}
}
