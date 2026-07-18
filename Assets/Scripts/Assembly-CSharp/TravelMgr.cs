using System.Collections.Generic;
using UnityEngine;
using com.cyborgAssets.inspectorButtonPro;

public class TravelMgr : MonoBehaviour
{
	public TravelData data;

	public List<PlantType> ulockedPlants_temp;

	public static Dictionary<SynergyType, BaseSynergyData> SynergysData;

	public static Dictionary<InvestBuff, InvestBuffData> InvestBuffsData;

	public static Dictionary<AdvBuff, BaseBuff<AdvBuff>> AdvBuffData;

	public static Dictionary<TravelDebuff, BaseBuff<TravelDebuff>> DeBuffData;

	public TravelPackage TravelPackage;

	public float damageReduction;

	public float luckyStrike;

	public float luckyDamage;

	public float damageAmplification;

	public bool plantZeroHealth;

	private static TravelMgr _instance;

	public float DamageAmplification => 0f;

	public float LuckyStrike => 0f;

	public int BasicDamage => 0;

	public static TravelMgr Instance => null;

	public void OnGameStart(Board board)
	{
	}

	public void OnBoardStart(Board board)
	{
	}

	public void OnBoardEnd(Board board)
	{
	}

	public void UpdateRandom()
	{
	}

	public void OnUpdate()
	{
	}

	public void GetInvestBuff(InvestBuff buff)
	{
	}

	public void UnlockPlant(TravelUnlocks unlock)
	{
	}

	public void GetNormalBuff(AdvBuff buff)
	{
	}

	public void GetUltiBuff(UltiBuff buff, bool upgrade = false)
	{
	}

	public void GetDebuff(TravelDebuff buff)
	{
	}

	public List<TravelUnlocks> GetUnlocksPool()
	{
		return null;
	}

	public List<AdvBuff> GetAdvancedBuffPool(bool inStore = false)
	{
		return null;
	}

	public List<UltiBuff> GetUltiBuffPool()
	{
		return null;
	}

	public List<TravelDebuff> GetDebuffPool()
	{
		return null;
	}

	public void ReinforcePlant(Board board, Plant plant)
	{
	}

	public void ReinforceZombie(Zombie zombie)
	{
	}

	[ProButton]
	public void UpdateSynergies()
	{
	}

	public int GetInvestLevel(InvestBuff investBuff)
	{
		return 0;
	}

	public bool IsMini(AdvBuff advBuff)
	{
		return false;
	}

	public HashSet<AdvBuff> GetAllNormalUltimatePlantBuffID()
	{
		return null;
	}

	public static PlantType GetPlantTypeByAdvBuff(object buff)
	{
		return default(PlantType);
	}

	public int GetPlantBuffUnlockCount(PlantType plantType)
	{
		return 0;
	}

	public int StrongUltiPlantBuffUnlockCount(PlantType plantType)
	{
		return 0;
	}

	public bool WeakUltiPlantBuffUnlock(PlantType plantType)
	{
		return false;
	}

	public bool StrongUltiPlantBuffUnlock(PlantType plantType)
	{
		return false;
	}

	public static bool IsCurseBuff(AdvBuff buff)
	{
		return false;
	}

	public static bool IsRandomBuff(AdvBuff buff)
	{
		return false;
	}

	public static bool IsRogueBuff(AdvBuff buff)
	{
		return false;
	}

	public static int GetStringUltimtePlantIndex(PlantType plantType)
	{
		return 0;
	}

	public string GetText(object buff)
	{
		return null;
	}

	public void Clear()
	{
	}

	static TravelMgr()
	{
	}
}
