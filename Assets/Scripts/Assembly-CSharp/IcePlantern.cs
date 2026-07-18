using System.Collections.Generic;
using UnityEngine;

public class IcePlantern : Plantern
{
	public GameObject lightPrefab;

	private readonly HashSet<Zombie> processedZombie;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override GameObject GetLight()
	{
		return null;
	}
}
