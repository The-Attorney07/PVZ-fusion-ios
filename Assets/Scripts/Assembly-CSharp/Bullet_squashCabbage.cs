using UnityEngine;

public class Bullet_squashCabbage : Bullet
{
	public GameObject littleCabbagePrefab;

	public int small;

	public override void InitData()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}

	public override void HitLand()
	{
	}
}
