using UnityEngine;

public class PlaceRule : MonoBehaviour
{
	public Board board;

	public bool CheckPlace(PlantType thePlantType, int theColumn, int theRow, bool force)
	{
		return false;
	}

	private bool IsBusterRule(PlantType thePlantType, int theColumn, int theRow)
	{
		return false;
	}

	private bool CheckLevelRule(PlantType thePlantType)
	{
		return false;
	}

	private bool CheckTileTypeRule(PlantType thePlantType, BoxType boxType)
	{
		return false;
	}

	private bool CheckLilyPadRequirement(PlantType thePlantType, BoardGrid boxInfo)
	{
		return false;
	}

	private bool CheckPotRequirement(PlantType thePlantType, BoardGrid boxInfo)
	{
		return false;
	}

	private bool CheckPumpkinRule(PlantType thePlantType, BoardGrid boxInfo)
	{
		return false;
	}
}
