using System.Collections.Generic;

public class PeaShooter : Shooter, IEnPoweredPlant
{
	public List<Empowerment> Empowerments { get; set; }

	public float StrikeRate { get; set; }

	public float StrikeDamage { get; set; }

	public float DamageMultiplier { get; set; }

	public int GetLastDamage(float damage)
	{
		return 0;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override BulletMoveWay GetBulletMoveWay()
	{
		return default(BulletMoveWay);
	}

	protected override Bullet Shoot1()
	{
		return null;
	}
}
