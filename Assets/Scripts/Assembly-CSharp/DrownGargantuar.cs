using System.Collections.Generic;
using UnityEngine;

public class DrownGargantuar : Gargantuar
{
	public List<GameObject> weapons;

	protected override void Awake()
	{
	}

	protected override void SetWeapon()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override Zombie AnimThrow()
	{
		return null;
	}

	protected void SetWeapon(Vector2 position)
	{
	}

	protected override void CrashPlant(Plant plant, bool crash)
	{
	}

	private void InWater()
	{
	}
}
