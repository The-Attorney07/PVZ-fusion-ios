using System.Collections.Generic;
using UnityEngine;

public class ScaredyPot : Pot
{
	public GameObject tear;

	private readonly HashSet<Plant> effectPlants;

	private float effect;

	private float timer;

	protected override void FixedUpdate()
	{
	}

	private void Check()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
