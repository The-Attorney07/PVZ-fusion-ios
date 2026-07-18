using System.Collections.Generic;

public class AdvantureConfig
{
	public static AdvantureData data;

	public static Dictionary<AdvantureLevel, ILevelStrategy> _levelStrategies;

	private static readonly Dictionary<PlantType, AdvantureLevel> unlockLevels;

	private static void InitializeStrategies()
	{
	}

	public static void Advanture2Setting(Board board, AdvantureLevel level)
	{
	}

	public static bool MixLimit(PlantType plantType)
	{
		return false;
	}

	public static List<PlantType> GetRandomPlantTypes(AdvantureLevel level)
	{
		return null;
	}

	public static void PreSelectCard(InitBoard board)
	{
	}

	public static bool TryGetRandomZombieTypes(AdvantureLevel level, out List<ZombieType> zombieTypes)
	{
		zombieTypes = null;
		return false;
	}

	private static AdvantureMission GetMission(Board board, AdvantureLevel level)
	{
		return null;
	}

	public static int GetMaxWave(AdvantureLevel level)
	{
		return 0;
	}

	public static List<ZombieType> GetZombieTypes(AdvantureLevel level)
	{
		return null;
	}

	public static List<PlantType> GetConveyPlants(AdvantureLevel level)
	{
		return null;
	}

	public static PlantType GetBasicPlantType(AdvantureLevel level)
	{
		return default(PlantType);
	}

	public static SceneType GetSceneType(AdvantureLevel level)
	{
		return default(SceneType);
	}

	public static void SubmitPlantConfig(AdvantureMission mission, PlantType needType, int needCount, MissionResult result)
	{
	}

	public static void SetMissionDescription(AdvantureMission mission, AdvantureLevel level)
	{
	}

	public static bool CheckPlantUnlock(PlantType plantType)
	{
		return false;
	}

	public static void LoadData(AdvantureData advantureData)
	{
	}

	public static bool IsAutoChess()
	{
		return false;
	}

	static AdvantureConfig()
	{
	}
}
