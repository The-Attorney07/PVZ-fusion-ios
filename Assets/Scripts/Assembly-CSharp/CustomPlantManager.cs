using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CustomPlantManager : MonoBehaviour
{
	public static List<CustomPlant> plants;

	public static CustomPlantManager Instance;

	public PlantType thePlantType;

	public readonly int maxAbility;

	public TextMeshProUGUI abilityText;

	public TMP_InputField attackDamage;

	public TMP_InputField attackInterval;

	public TMP_InputField theHealthText;

	public TMP_InputField theCD;

	public TMP_InputField theSun;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private int CalculateAbility()
	{
		return 0;
	}

	public bool CheckSave()
	{
		return false;
	}

	public static void SaveData(CustomPlant plant)
	{
	}

	public static SavedCustomPlantData GetData()
	{
		return null;
	}

	public static void InitPlants()
	{
	}

	public static bool SetCustomPlant(Plant plant)
	{
		return false;
	}

	public static CustomPlant GetPlantData(PlantType thePlantType)
	{
		return null;
	}

	public static bool SetCustomCard(CardUI card)
	{
		return false;
	}

	private static string GetPath()
	{
		return null;
	}
}
