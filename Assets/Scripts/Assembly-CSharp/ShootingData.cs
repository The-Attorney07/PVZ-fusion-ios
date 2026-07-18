using System.Collections.Generic;

public static class ShootingData
{
	public static readonly List<List<PlantType>> UpgradeRoute_8;

	private static readonly Dictionary<PlantType, int> UpgradeCost_8;

	public static readonly List<List<PlantType>> UpgradeRoute_7;

	private static readonly Dictionary<PlantType, int> UpgradeCost_7;

	public static readonly List<List<PlantType>> UpgradeRoute_6;

	private static readonly Dictionary<PlantType, int> UpgradeCost_6;

	public static readonly List<List<PlantType>> UpgradeRoute_Chess;

	private static readonly Dictionary<PlantType, int> UpgradeCost_Chess;

	public static List<PlantType> GetPlants(ChallengeLevel level)
	{
		return null;
	}

	public static bool Chess(CardUI card)
	{
		return false;
	}

	public static bool Shooting6(CardUI card)
	{
		return false;
	}

	public static bool Shooting8(CardUI card)
	{
		return false;
	}

	public static bool Shooting7(CardUI card)
	{
		return false;
	}

	private static List<Plant> TurnPlantsToNewPlants(CardUI card, PlantType newType, PlantType nextType)
	{
		return null;
	}

	public static void ChangeCost(PlantType theSeedType, CardUI card)
	{
	}

	private static void ResurrectionPlant(CardUI card)
	{
	}

	private static void ChangeCardSprite(PlantType theSeedType, CardUI card)
	{
	}
}
