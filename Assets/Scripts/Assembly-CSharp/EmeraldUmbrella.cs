using UnityEngine;

public class EmeraldUmbrella : SuperUmbrella
{
	protected virtual void OnTriggerEnter2D(Collider2D collision)
	{
	}

	protected override void FixedUpdate()
	{
	}

	private void ConvertUpdate()
	{
	}

	protected override void ConvertZombie(Zombie zombie, float goldRatio, float silverRatio)
	{
	}

	private void AdjustBulletSpeed(Bullet bullet)
	{
	}

	private Plant GetEmeraldUmbrella()
	{
		return null;
	}

	private void ReinforceBullet(Bullet bullet, int theRow)
	{
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	protected Zombie UmbrellaSearchZombie()
	{
		return null;
	}
}
