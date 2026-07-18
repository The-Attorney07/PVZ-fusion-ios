using System;
using System.Collections.Generic;

[Serializable]
public class GodData
{
	public List<RouteChoice> plantRouteChoices;

	public List<PlantType> unlockedPlants;

	public int GetRouteChoice(PlantType plant)
	{
		return 0;
	}

	public void SetRouteChoice(PlantType plant, int routeIndex)
	{
	}
}
