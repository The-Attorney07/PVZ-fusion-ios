using UnityEngine;

public class SniperPuff : Shooter
{
	private int shootCount;

	protected override void AttributeEvent()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void UpdateAttackCountDown()
	{
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
