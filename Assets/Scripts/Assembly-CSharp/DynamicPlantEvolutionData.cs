using System.Collections.Generic;
using PlantEvolution;

public class DynamicPlantEvolutionData : PlantEvolutionData
{
	private string basePlantStr;

	private List<PlantEvolutionConfigLoader.RouteConfig> routes;

	private Dictionary<PlantType, PlantEvolutionConfigLoader.StageConfig> stageProperties;

	public DynamicPlantEvolutionData(string basePlantStr, List<PlantEvolutionConfigLoader.RouteConfig> routes)
	{
	}

	private void ParseStageProperties()
	{
	}

	public override PlantType GetBasePlant()
	{
		return default(PlantType);
	}

	public override List<PlantEvolutionRoute> GetRoutes()
	{
		return null;
	}

	public override void ReinforcePlant(Plant plant)
	{
	}
}
