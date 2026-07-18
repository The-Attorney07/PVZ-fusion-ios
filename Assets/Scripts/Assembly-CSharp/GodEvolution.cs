using System.Collections.Generic;
using PlantEvolution;

public static class GodEvolution
{
	private static Dictionary<PlantType, PlantEvolutionData> currentPlantEvolutions;

	private static readonly Dictionary<PlantType, PlantEvolutionData> originalPlantEvolutions;

	public static Dictionary<PlantType, PlantEvolutionData> Evolutions
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	static GodEvolution()
	{
	}

	private static void InitEvolutionData()
	{
	}

	public static void LoadDynamicFromConfig(PlantEvolutionConfigLoader.EvolutionConfig config)
	{
	}

	private static void LoadFromJson()
	{
	}

	public static void ReloadConfig()
	{
	}

	public static PlantEvolutionData GetPlantEvolution(PlantType plantType)
	{
		return null;
	}

	public static PlantType GetBasePlant(PlantType plantType)
	{
		return default(PlantType);
	}
}
