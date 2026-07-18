using System.Collections.Generic;

public class AutoChessManager
{
	public const int StoreCount = 5;

	public const int StartLevel = 3;

	private static readonly Dictionary<int, List<PlantType>> plantCostDic;

	private static readonly Dictionary<int, Dictionary<int, int>> CardLevelConfigs;

	public static List<PlantType> GetRandomPlants(int storeLevel = 3, int randomCount = 5)
	{
		return null;
	}

	public static int GetPlantCost(PlantType thePlantType)
	{
		return 0;
	}

	private static Dictionary<int, int> GetCardLevelProbability(int level)
	{
		return null;
	}
}
