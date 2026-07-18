using System.Collections.Generic;
using UnityEngine;

public class EndoFlameGirl : Shooter
{
	public List<Transform> shoots;

	protected override Bullet Shoot1()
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
}
