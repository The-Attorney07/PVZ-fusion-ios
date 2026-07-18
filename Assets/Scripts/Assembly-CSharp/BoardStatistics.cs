using System;
using System.Collections.Generic;
using RhythmGame;
using UnityEngine;

[Serializable]
public class BoardStatistics
{
	[Header("游戏基本信息")]
	private Board board;

	public GameResult gameResult;

	public long startTimeTicks;

	public long endTimeTicks;

	public float gameDuration;

	[Header("资源统计")]
	public int finalSun;

	public int sunProduced;

	public int sunConsumed;

	public int finalMoney;

	public int moneyEarned;

	public int moneyConsumed;

	[Header("战斗统计")]
	public int zombiesKilled;

	public int zombiesMindControlled;

	public Dictionary<ZombieType, int> zombiesKilledByType;

	public float totalZombieDamage;

	[Header("植物统计")]
	public int plantsPlanted;

	public int plantsDeath;

	public int plantsShoveled;

	public Dictionary<PlantType, PlantStatisticsDetail> plantDetails;

	[Header("波次统计")]
	public int currentWave;

	public int maxWave;

	[Header("扣分项")]
	public int mowerUsedCount;

	public ComboManager comboManager;

	public BoardStatistics(Board board)
	{
	}

	public void Repair(Board board)
	{
	}

	public void Reset()
	{
	}

	public void GameOver(GameResult result)
	{
	}
}
