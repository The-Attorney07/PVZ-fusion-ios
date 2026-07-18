using System;
using System.Collections.Generic;

[Serializable]
public class SurvivalData
{
	public List<SavePlantData> plants;

	public SaveBoardData boardData;

	public TravelData travelData;

	public List<PlantType> cardOnBank;

	public PetData petData;

	public GodData godData;

	public CampType campType;

	public LeaderType leaderType;

	public List<ZombieType> zombie_a;

	public List<ZombieType> zombie_b;

	public List<ZombieType> zombie_c;

	public ZombieType bossType;

	public List<PlantType> rogueCards;
}
