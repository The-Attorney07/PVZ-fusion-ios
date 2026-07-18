using System;
using System.Collections.Generic;

public class PlantDataManager
{
	[Serializable]
	public class PlantData
	{
		public PlantType thePlantType;

		public float attackInterval;

		public float produceInterval;

		public int attackDamage;

		public int maxHealth;

		public float cd;

		public int cost;

		public PlantData()
		{
		}

		public PlantData(PlantData plantData)
		{
		}
	}

	private static readonly Dictionary<PlantType, PlantData> PlantData_Default;

	private static readonly Dictionary<PlantType, PlantData> PlantData_Modified;

	public static PlantData GetPlantData(PlantType plantType)
	{
		return null;
	}

	public static PlantData GetPlantOriginalData(PlantType plantType)
	{
		return null;
	}

	public static void ModifyPlant(CustomizedPlant plant)
	{
	}

	public static void Init()
	{
	}

	public static void ApplyModify()
	{
	}

	public static void ApplyModify(CustomizedPlant plant)
	{
	}
}
