using System;

[Serializable]
public class SavePlantData
{
	public int thePlantColumn;

	public int thePlantRow;

	public PlantType thePlantType;

	public int thePlantHealth;

	public PlantType theLilyType;

	public int thePlantStage;

	public int theAttributeCount;

	public int theLevel;

	public bool imitatless;

	public bool diemeanlose;

	public bool uncrashable;

	public Towards towards;

	public TowerUpgradeType upgradeType;

	public SavePlantData(Plant plant)
	{
	}

	public Plant SetPlant()
	{
		return null;
	}

	public void LoadData(Plant plant)
	{
	}
}
