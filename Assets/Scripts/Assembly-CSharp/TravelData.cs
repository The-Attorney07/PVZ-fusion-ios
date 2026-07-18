using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TravelData
{
	public List<TravelUnlocks> unlockedPlants;

	public List<AdvBuff> advBuffs;

	public List<AdvBuff> advBuffs_lv2;

	public List<TravelDebuff> travelDebuffs;

	public List<PlantType> unlockedWeaks;

	public List<InvestBuff> investmentBuffs;

	public List<UltiBuff> ultiBuffs;

	public List<UltiBuff> ultiBuffs_lv2;

	[Header("长期数据")]
	public int difficulty;

	public int shieldCount;

	public int extraRefreshCount;

	public float moreLuckyStrike;

	public float damageAmplification;

	public float pointsBonus;

	public bool usePoint;

	public bool hideActive;

	public float ArmorPiercing;

	public float jalaMore;

	private readonly Dictionary<PlantType, float> Speed_plant;

	private readonly Dictionary<PlantType, float> IDA_plant;

	[Header("临时数据")]
	public List<InvestBuff> investBuffs;

	[Header("关卡数据")]
	public ZombieType routeBossType;

	public TravelDifficulty travelDifficulty;

	public TravelProcess travelProcess;

	public bool invest_challenge;

	[NonSerialized]
	public int temp_round;

	[Header("旧版数据")]
	public bool curseMode;

	public int map;

	public bool Invest => false;

	public int GetBuffLevel(UltiBuff buff)
	{
		return 0;
	}

	public void Refresh()
	{
	}

	public void SetIDA(PlantType thePlantType, float value)
	{
	}

	public float GetIDA(PlantType plantType)
	{
		return 0f;
	}

	public void SetSpeed(PlantType thePlantType, float value)
	{
	}

	public float GetSpeed(PlantType plantType)
	{
		return 0f;
	}
}
