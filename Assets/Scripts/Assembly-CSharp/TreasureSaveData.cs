using System;
using System.Collections.Generic;

[Serializable]
public class TreasureSaveData
{
	public List<PlantType> collectedPlants;

	public List<TreasureCardData> treasureCards;

	public List<EquipmentData> equipmentData;

	public BigGardenData gardenData;

	public int treasureMoney;

	public int wareHouseLevel;
}
