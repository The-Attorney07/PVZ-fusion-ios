using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Money : MonoBehaviour
{
	public static Money Instance;

	public Transform moneyPos;

	public TextMeshProUGUI textMesh;

	public TextMeshProUGUI beanCount;

	public TextMeshProUGUI beanCount2;

	public GameObject count;

	private Board board;

	private readonly Dictionary<PlantType, PlantType> plantUpgrades;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void EnableMoneyBank()
	{
	}

	public void ReinforcePlant(Plant plant)
	{
	}

	private void UsedEvent(int theColumn, int theRow, int cost)
	{
	}

	private void OtherSuperSkill(Plant originalPlant)
	{
	}

	private int GetUpgradeCost(PlantType thePlantType)
	{
		return 0;
	}

	private static int GetSuperSkillCost(PlantType thePlantType)
	{
		return 0;
	}

	public static bool IsGoldPlant(PlantType thePlantType)
	{
		return false;
	}
}
