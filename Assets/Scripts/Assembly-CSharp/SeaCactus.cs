using UnityEngine;

public class SeaCactus : Shooter
{
	private int growLevel;

	protected override void Start()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public void Grow()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}
}
