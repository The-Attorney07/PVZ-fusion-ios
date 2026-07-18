using System.Collections.Generic;

public class ElementUpgrade : SpecialCard
{
	private static Dictionary<PlantType, List<PlantType>> _directUpgradeCache;

	private static Dictionary<PlantType, HashSet<PlantType>> _allUpgradePathsCache;

	public override void ClickedEvent()
	{
	}

	public static void OnElementUpgrade()
	{
	}

	private static void BuildDirectUpgradeCache()
	{
	}

	private static void ProcessRecipesUpgrades()
	{
	}

	private static void ProcessSpecialUpgrades()
	{
	}

	private static void BuildAllUpgradePathsCache()
	{
	}

	public static List<PlantType> GetPossibleUpgradeTypes(PlantType plantType, bool includeIndirect)
	{
		return null;
	}

	private void UpgradeCard(CardUI card)
	{
	}
}
