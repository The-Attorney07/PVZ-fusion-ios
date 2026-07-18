using UnityEngine;

public class ThreeTorch : Plant
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private Bullet CreateInheritedBullet(Bullet sourceBullet, float x, float y, int row, BulletType bulletType, BulletMoveWay moveWay = BulletMoveWay.MoveRight)
	{
		return null;
	}

	private void FirePeas(Bullet bullet)
	{
	}
}
