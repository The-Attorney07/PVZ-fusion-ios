using System.Collections.Generic;
using UnityEngine;

public class StarScaredyShroom : ScaredyShroom
{
	public List<Transform> shoots;

	protected override void GetNearZombies()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void PlantShootUpdate()
	{
	}
}
