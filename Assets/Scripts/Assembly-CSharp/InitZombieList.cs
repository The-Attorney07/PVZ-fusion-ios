using System.Collections.Generic;

public static class InitZombieList
{
	private static int multiplier;

	public static int theMaxWave;

	public static List<List<ZombieSpawnData>> zombieList;

	public static HashSet<ZombieType> zombieTypeList;

	private static readonly bool[] allow;

	private static int zombiePoint;

	private static readonly List<ZombieType> zombieInLandNormal;

	private static readonly List<ZombieType> zombieInLandHard;

	private static readonly List<ZombieType> zombieInPoolNormal;

	private static readonly List<ZombieType> zombieInPoolHard;

	private static readonly List<ZombieType> zombieInTravel_water;

	private static readonly List<ZombieType> zombieInTravel_snow;

	private static readonly List<ZombieType> zombieInTravel_land;

	public static List<ZombieType> allowAllzombies;

	public static void InitZombie(LevelType theLevelType, int theLevelNumber, SceneType sceneType = SceneType.Day, int theSurvivalRound = 0)
	{
	}

	private static void UltimateBoss(int currentWave)
	{
	}

	private static void TryAddBoss(ZombieType zombieType, int currentWave, int minWave)
	{
	}

	private static bool ShootingLimit(ZombieType theZombieType, int wave)
	{
		return false;
	}

	private static bool TowerLimit(ZombieType theZombieType, int wave)
	{
		return false;
	}

	private static bool WheatProtectionLimit(ZombieType theZombieType, int wave)
	{
		return false;
	}

	private static int AddZombieToList(ZombieType zombieType, int wave)
	{
		return 0;
	}

	public static int GetPoint(ZombieType zombieType)
	{
		return 0;
	}

	private static void SurvivalZombieTypeSpawn(int theLevelNumber, int theRound, SceneType sceneType)
	{
	}

	private static void SetTravelZombie(int theLevel, int theRound, SceneType sceneType)
	{
	}

	public static void TravelLandGroup(int group)
	{
	}

	public static void TravelWaterGroup(int group)
	{
	}

	private static void AdvantureZombieTypeSpawn(int theLevelNumber)
	{
	}

	private static void SetAllowZombieTypeSpawn(LevelType theLevelType, int theLevelNumber)
	{
	}

	private static void NewAdvSpawner(int theLevelNumber)
	{
	}

	private static void AbyssLevelSpawner(int theLevelNumber)
	{
	}

	public static void SkinLevelSpawner(int theLevelNumber)
	{
	}

	private static void AllowZombies(List<ZombieType> zombieTypes)
	{
	}

	private static void ChallengeSpawner(int theLevelNumber)
	{
	}

	private static List<ZombieType> GetRandomZombiesFromLandNormal()
	{
		return null;
	}

	public static List<ZombieType> GetRandomZombiesFromLandHard()
	{
		return null;
	}

	private static List<ZombieType> GetRandomZombiesFromPoolNormal()
	{
		return null;
	}

	private static List<ZombieType> GetRandomZombiesFromPoolHard()
	{
		return null;
	}

	private static List<ZombieType> GetTravelZombieWater()
	{
		return null;
	}

	public static List<ZombieType> GetTravelZombieLand()
	{
		return null;
	}

	private static ZombieType PickZombie()
	{
		return default(ZombieType);
	}

	private static void InitList()
	{
	}

	private static void LandNormal()
	{
	}

	public static void LandHard()
	{
	}

	private static void SnowHard()
	{
	}

	private static void PoolNormal()
	{
	}

	private static void PoolHard()
	{
	}

	public static void RoofHard()
	{
	}

	private static void TravelWater()
	{
	}

	private static void TravelUltimate(int count)
	{
	}

	public static void TravelLand()
	{
	}

	private static void AllowNormal()
	{
	}

	private static void AllowDay()
	{
	}

	private static void AllowDayNormal()
	{
	}

	private static void AllowNightNormal()
	{
	}

	private static void AllowNight()
	{
	}

	private static void AllowEliteNight()
	{
	}

	private static void AllowPlantZombie()
	{
	}

	public static void AllowAllTravel()
	{
	}

	private static void AllowUltimate(int count)
	{
	}
}
