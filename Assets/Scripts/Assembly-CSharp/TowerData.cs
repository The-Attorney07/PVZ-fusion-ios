using System.Collections.Generic;

public class TowerData
{
	public static readonly Dictionary<PlantType, int> UnlockPlantLevel;

	public static readonly Dictionary<PlantType, (string upgrade1, string upgrade2)> TowerUpgradeDescription;

	private static readonly Dictionary<int, string> mapData;

	private static Dictionary<TowerBuff, string> TowerBuffDescriptions;

	public static ZombieType GetZombieTypeInRow(int level, int row, ZombieType zombieType)
	{
		return default(ZombieType);
	}

	public static int GetRow(int level, int wave, ZombieType zombieType)
	{
		return 0;
	}

	public static Towards GetNextTowards(Towards towards, PlantType plantType)
	{
		return default(Towards);
	}

	public static int GetWave(int level)
	{
		return 0;
	}

	public static string GetTowerMap(int level)
	{
		return null;
	}

	public static void SetBoxData(Board board, int level)
	{
	}

	public static List<ZombieType> GetZombieTypes(int level)
	{
		return null;
	}

	public static List<ZombieType> GetEndlessType(SurvivalLevel level, int round)
	{
		return null;
	}

	public static void SetCamera()
	{
	}
}
