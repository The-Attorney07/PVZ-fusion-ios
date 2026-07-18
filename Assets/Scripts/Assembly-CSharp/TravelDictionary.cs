using System.Collections.Generic;

public static class TravelDictionary
{
	public static Dictionary<ZombieType, TravelPackage> travelPackages;

	public static Dictionary<TravelUnlocks, PlantType> UnlockToPlant;

	public static Dictionary<PlantType, TravelUnlocks> PlantToUnlock;

	public static readonly Dictionary<PlantType, (PlantType? subType, object buff1, object buff2, bool isStrongUltimate)> PlantInfo;

	public static readonly Dictionary<TravelDebuff, (string description, ZombieType zombieType)> debuffData;

	public static readonly HashSet<AdvBuff> CurseBuffs;

	public static readonly HashSet<AdvBuff> RandomBuffs;

	public static readonly HashSet<AdvBuff> RogueBuffs;

	public static Dictionary<AdvBuff, string> advancedBuffsText;

	public static readonly Dictionary<UltiBuff, string> ultimateBuffsText;

	public static readonly Dictionary<TravelUnlocks, string> unlocksText;

	public static Dictionary<AdvBuff, PlantType> AdvBuffPlantPairs;

	public static List<PlantType> allStrongUltimtePlant;

	static TravelDictionary()
	{
	}
}
