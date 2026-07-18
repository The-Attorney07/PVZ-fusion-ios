using System.Collections.Generic;
using UnityEngine;

public class GodManager : MonoBehaviour
{
	public static GodData godData;

	public static GodManager Instance;

	public bool custom;

	private bool toggle;

	private readonly Dictionary<PlantType, Plant> currentPlants;

	private readonly Dictionary<CardUI, PlantType> cardBaseTypes;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ClickCard(CardUI card)
	{
	}

	private void OnUpdated(CardUI card)
	{
	}

	public static bool TryGetEvolvedPlant(PlantType basePlant, PlantType plantType, out PlantType evolvedType)
	{
		evolvedType = default(PlantType);
		return false;
	}
}
