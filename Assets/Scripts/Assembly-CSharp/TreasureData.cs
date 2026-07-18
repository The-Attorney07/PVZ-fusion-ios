using System.Collections.Generic;
using UnityEngine;

public class TreasureData
{
	public static List<TreasureCardData> treasureCards;

	public static HashSet<PlantType> collectedPlants;

	public static List<EquipmentData> equipmentData;

	public static BigGardenData gardenData;

	public static TreasureDifficulty difficulty;

	public static SceneType levelSceneType;

	public static int treasureMoney;

	public static int wareHouseLevel;

	public static bool autoCollect;

	public const int Durbility = 40;

	public static List<ZombieType> NormalZombieTypes;

	public static List<ZombieType> HardZombieTypes;

	public static List<ZombieType> HellZombieTypes;

	public static List<ZombieType> NormaWaterTypes;

	public static List<ZombieType> HardWaterTypes;

	public static List<ZombieType> HallWaterTypes;

	public static List<ZombieType> UpgradeWaterTypes;

	private static readonly Dictionary<EquipmentType, (int cost, string name)> EquipmentCost;

	public static bool WareHouseUnfull => false;

	public static List<ZombieType> LevelZombieTypes => null;

	public static void ResetLevel()
	{
	}

	public static void GetCard(TreasureCardData data)
	{
	}

	public static TreasureSaveData SaveData()
	{
		return null;
	}

	public static void LoadData(TreasureSaveData saved)
	{
	}

	public static List<ZombieType> GetZombieType()
	{
		return null;
	}

	public static void DropCard(Vector2 position)
	{
	}

	public static CardLevel GetCardLevel(PlantType thePlantType)
	{
		return default(CardLevel);
	}

	public static int GetPlantCost(PlantType thePlantType)
	{
		return 0;
	}

	public static void LevelEnd()
	{
	}

	public static int GetBuffCost()
	{
		return 0;
	}

	public static (int, int) GetEquipmentCount(EquipmentType equipmentType)
	{
		return default((int, int));
	}

	public static (int, string) GetEquipmentCostAndName(EquipmentType equipmentType)
	{
		return default((int, string));
	}
}
