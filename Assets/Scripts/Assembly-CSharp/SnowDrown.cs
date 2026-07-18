using UnityEngine;

public class SnowDrown : DrownZombie
{
	public GameObject weaponPrefab;

	protected override DrownProjectile GetDrownWeapon()
	{
		return null;
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}
}
