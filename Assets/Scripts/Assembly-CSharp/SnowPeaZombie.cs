using UnityEngine;

public class SnowPeaZombie : PeaShooterZ
{
	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public override void SetCold(float time, int coldLevel = 0, bool fromFreeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}
}
