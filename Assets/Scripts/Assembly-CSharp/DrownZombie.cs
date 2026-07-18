using UnityEngine;

public class DrownZombie : Zombie
{
	protected float throwTime;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	private void StartThrow()
	{
	}

	protected virtual DrownProjectile GetDrownWeapon()
	{
		return null;
	}

	private void AnimThrow()
	{
	}

	private void Shoot(int mindistance)
	{
	}

	private bool CheckPlant(Plant plant)
	{
		return false;
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}
}
