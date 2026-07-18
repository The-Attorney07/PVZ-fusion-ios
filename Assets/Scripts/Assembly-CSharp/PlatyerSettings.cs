using System;
using System.Collections.Generic;

[Serializable]
public class PlatyerSettings
{
	public int advLevel;

	public int advZhouMu;

	public int newAdvArrivedLevel;

	public int advanture2Level;

	public int playerShootingArrivedLevel;

	public int towerLevel;

	public long theMoneyCount;

	public bool[] advLevelCompleted;

	public bool[] clgLevelCompleted;

	public bool[] gameLevelCompleted;

	public bool[] survivalLevelCompleted;

	public List<int> tutorLevelCompleted;

	public List<int> skinLevelCompleted;

	public List<int> customCompleted;

	public List<string> nameLevelCompleted;

	public List<PlantType> randomPlantInZhouMu;

	public List<PlantType> bannedInPVPScaryPot;

	public List<ZombieType> bannedInPVPScaryPot_zombie;

	public List<PlantSkinData> plantSkinData;

	public GodData godData;

	public AbyssData abyssData;

	public TreasureSaveData treasureSaveData;

	public AdvantureData advantureData;

	public GameConfig config;
}
