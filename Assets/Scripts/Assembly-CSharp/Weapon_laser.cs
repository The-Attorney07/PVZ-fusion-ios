using System.Collections.Generic;

public class Weapon_laser : PlayerWeapon
{
	public List<Zombie> targetZombies;

	public List<Weapon_laser_light> weapon_Laser_Lights;

	public override void OnUpdate()
	{
	}

	private void UpdateLaser()
	{
	}

	private Weapon_laser_light GetFreeWeapon()
	{
		return null;
	}

	private bool CheckLightTarget(Zombie zombie)
	{
		return false;
	}

	private void OnDestroy()
	{
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	private void SearchZombie()
	{
	}

	private bool AddZombie(Zombie zombie)
	{
		return false;
	}

	protected override void Shoot()
	{
	}
}
