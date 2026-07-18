using System;
using System.Collections.Generic;

[Serializable]
public class RogueManager
{
	private static RogueManager _instance;

	public CampType campType;

	public LeaderType leaderType;

	public List<PlantType> rogueCards;

	public List<ZombieType> zombies_a;

	public List<ZombieType> zombies_b;

	public List<ZombieType> zombies_c;

	public ZombieType boss;

	private float timer;

	public static RogueManager Instance => null;

	public void Clear()
	{
	}

	public void OnUpdate(Board board)
	{
	}

	public void UpdateBox(int theColumn, int theRow)
	{
	}

	private void UpdateLeaderBonus(int theColumn, int theRow)
	{
	}

	private void UpdateCampBonus(int theColumn, int theRow)
	{
	}

	public void CrisisManifested(int level, bool refresh = false)
	{
	}

	public void InitLevel(Board board)
	{
	}

	public List<ZombieType> GetZombieTypes(int round)
	{
		return null;
	}

	public void LoadData(SurvivalData survivalData)
	{
	}

	private List<ZombieType> GetRandomZombies(int level)
	{
		return null;
	}
}
