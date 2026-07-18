using System;
using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class AbyssManager : MonoBehaviour
{
	[Serializable]
	private class Timer
	{
		public float Interval;

		public float RemainingTime;

		public Action<Board> Action;

		public Timer(float interval, Action<Board> action, bool startImmediately)
		{
		}

		public void Update(Board board, float deltaTime)
		{
		}
	}

	private static AbyssManager _instance;

	public AbyssData abyssData;

	public Dictionary<AbyssBuff, (int value, float valuePercent)> currentBuffs;

	public AbyssBuffType favoriteType;

	public int hardLevel;

	public float levelTime;

	public int recoverCount;

	public int superPlantCount;

	public int ultiPlantCount;

	public int maxPlantCount;

	public int extraSun;

	public int cardLessCost;

	public float damage;

	public float strikeRate;

	public float strikeDmg;

	public float attackSpeed;

	public float gloveSpeed;

	public float cardSpeed;

	public float hammerSpeed;

	public float plantDefance;

	public float zombieSlowMultiplyer;

	public float hypnoZombieMultiplyer;

	public int count_live;

	public int count_cold;

	public int count_hypno;

	public int count_fire;

	public int count_poison;

	public AbyssStatistic abyssStatistic;

	[SerializeField]
	private List<Timer> timers;

	public readonly Dictionary<int, List<EnvironmentType>> levelEnvironment;

	public static AbyssManager Instance => null;

	public int Money
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int LiveCount => 0;

	public int ColdCount => 0;

	public int HypnoCount => 0;

	public int FireCount => 0;

	public int PoisonCount => 0;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void ResetAdder()
	{
	}

	public void UpdateStatistics()
	{
	}

	public void LevelSettings(Board board, int level)
	{
	}

	private void LoadPlant()
	{
	}

	public void OnPlantCreate(Plant plant)
	{
	}

	public void LevelVictory()
	{
	}

	private void EnvironmentSettings(Board board, int level)
	{
	}

	public void ReinforcePlant(Plant plant)
	{
	}

	public void GetBuff(AbyssBuff buffType)
	{
	}

	private void GetRandomBuff(int count)
	{
	}

	public List<AbyssBuff> GetBuffPool()
	{
		return null;
	}

	private void AbyssUpdate(Board board)
	{
	}

	public void AddTimer(float interval, Action<Board> action, bool startImmediately = true)
	{
	}

	public SceneType GetSceneType(int level)
	{
		return default(SceneType);
	}

	public List<ZombieType> Spawner(int level)
	{
		return null;
	}

	[ProButton]
	public void ReloadData()
	{
	}

	[ProButton]
	public void ShowDic()
	{
	}
}
