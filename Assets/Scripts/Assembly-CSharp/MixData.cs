using System.Collections.Generic;

public class MixData
{
	public static readonly Dictionary<(PlantType, PlantType), PlantType> _recipes;

	public static readonly Dictionary<(PlantType, PlantType), PlantType> _recipes_random;

	public static readonly Dictionary<PlantType, (PlantType left, PlantType right)> _parentNodes;

	public static Dictionary<PlantType, List<PlantType>> BaseOfUltimatePlants;

	public static void InitMixData()
	{
	}

	public static void FirstMix()
	{
	}

	public static void PuffMix()
	{
	}

	private static void FogPlant()
	{
	}

	private static void RoofPlant()
	{
	}

	private static void InitTravel()
	{
	}

	private static void SubInit()
	{
	}

	private static void SpecialPlant()
	{
	}

	private static void AddRecipe(PlantType a, PlantType b, PlantType c)
	{
	}

	private static void AddOrderedRecipe(PlantType a, PlantType b, PlantType c)
	{
	}

	public static bool TryGetMix(PlantType a, PlantType b, out PlantType c, bool order = true)
	{
		c = default(PlantType);
		return false;
	}

	public static bool TryGetRandomMix(PlantType a, PlantType b, out PlantType c)
	{
		c = default(PlantType);
		return false;
	}

	public static void UpdateRandomMix()
	{
	}

	public static bool TryGetDisMix(PlantType thePlantType, out (PlantType left, PlantType right) data)
	{
		data = default((PlantType, PlantType));
		return false;
	}

	private static void HandleSubUlti()
	{
	}
}
