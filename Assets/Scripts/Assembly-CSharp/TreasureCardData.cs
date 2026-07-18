using System;

[Serializable]
public class TreasureCardData
{
	public PlantType thePlantType;

	public int durability;

	public int maxDurability;

	public long id;

	public bool equiped;

	public int oldColumn;

	public int oldRow;

	public bool fromOldGarden;

	public bool inGraden;

	public int theColumn;

	public int theRow;

	public ToolType needTool;

	public long nextTime;

	public int stage;

	public int waterLevel;

	public int cultivateLevel;

	public TreasureCardData(PlantType thePlantType, int durability, int maxDurability)
	{
	}

	public void Load(TreasureCard card)
	{
	}

	public void LoadGarden(BigGardenPlant plant)
	{
	}

	public void SaveFromGarden(BigGardenPlant plant)
	{
	}
}
