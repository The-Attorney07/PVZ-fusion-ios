using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GodShootingMenu : BaseMenu
{
	public GameObject sampleCardPrefab;

	public Transform basePlantsContainer;

	public Transform content;

	public GameObject sampleLayout;

	public GameObject sampleRoute;

	private readonly Dictionary<PlantType, GameObject> routes;

	private readonly Dictionary<PlantType, TextMeshProUGUI> yellowText;

	private void Start()
	{
	}

	private void InitBasePlant()
	{
	}

	private void InitRoutes()
	{
	}

	private void ShowRoutes(PlantType thePlantType)
	{
	}
}
