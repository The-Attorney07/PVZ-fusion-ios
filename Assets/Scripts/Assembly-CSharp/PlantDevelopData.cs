using System;
using System.Collections.Generic;

[Serializable]
public class PlantDevelopData
{
	public List<CustomizedPlant> plants;

	private readonly Dictionary<PlantType, CustomizedPlant> plantDic;

	public void CustomizePlant(CustomizedPlant plant)
	{
	}

	public bool TryGetCustomizedPlantInGame(PlantType thePlantType, out CustomizedPlant data)
	{
		data = null;
		return false;
	}

	public bool TryGetCustomizedPlant(PlantType thePlantType, out CustomizedPlant data)
	{
		data = null;
		return false;
	}

	public void UpdateDics()
	{
	}

	public void UpdateDic(CustomizedPlant data)
	{
	}
}
