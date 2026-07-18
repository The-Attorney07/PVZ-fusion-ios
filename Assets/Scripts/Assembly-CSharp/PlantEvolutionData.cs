using System.Collections.Generic;

public abstract class PlantEvolutionData
{
	public virtual PlantType GetBasePlant()
	{
		return default(PlantType);
	}

	public virtual List<PlantEvolutionRoute> GetRoutes()
	{
		return null;
	}

	public virtual void ReinforcePlant(Plant plant)
	{
	}
}
