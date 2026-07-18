using System.Collections.Generic;
using UnityEngine;

public class ShootingManager : MonoBehaviour
{
	public static ShootingManager Instance;

	public Board board;

	public int refreshCount;

	private int lastWave;

	public List<PlantType> YourPlants;

	public List<PlantType> RestPlants;

	public List<PlantType> AllPlants;

	public readonly List<List<PlantType>> UpgradeRoute;

	public readonly List<List<PlantType>> UpgradeRoute2;

	public readonly Dictionary<PlantType, int> UpgradeDamage;

	private void Awake()
	{
	}

	public Plant FindPlant(PlantType thePlantType)
	{
		return null;
	}

	public bool ClickCard(CardUI card)
	{
		return false;
	}

	public void Reinforce(Plant plant)
	{
	}

	public void LosePlant(PlantType thePlantType)
	{
	}

	public List<ShootingBuff> GetRandomUpgrades()
	{
		return null;
	}

	private void Update()
	{
	}

	public static ZombieType GetZombieType(int wave, ZombieType theZombieType)
	{
		return default(ZombieType);
	}

	public void ShowBuff()
	{
	}

	public void ContinueGame()
	{
	}

	public static PlantType GetPlantTypeByBuff(ShootingBuff shootingBuff)
	{
		return default(PlantType);
	}
}
