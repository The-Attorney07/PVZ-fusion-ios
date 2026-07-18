using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GoldScaryPot : Plant
{
	private readonly List<PlantType> storedPlants;

	private bool ulti;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override bool OnCrash()
	{
		return false;
	}

	public bool TryEatPlant(PlantType thePlantType)
	{
		return false;
	}

	public void Hit()
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
