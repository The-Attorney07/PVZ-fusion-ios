using UnityEngine;

public class RedEmeraldUmbrella : EmeraldUmbrella
{
	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public override void Block(Bullet bullet)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}
}
