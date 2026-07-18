using UnityEngine;

public class GoldThreeTorch : TorchWood
{
	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void FireBullet(Bullet bullet)
	{
	}

	private void SetBullet(int theRow, BulletType theBulletType, float theDamage, float speed, BulletMoveWay theMoveWay, float offset = 0f)
	{
	}
}
