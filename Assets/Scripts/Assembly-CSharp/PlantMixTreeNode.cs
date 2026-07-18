using System.Collections.Generic;

public class PlantMixTreeNode
{
	public PlantType PlantType { get; set; }

	public List<PlantMixTreeNode> DirectChildren { get; set; }

	public List<PlantMixTreeNode> AllDescendants { get; set; }

	public Dictionary<PlantType, PlantType> Recipes { get; set; }

	public int Depth { get; set; }

	public bool IsBasicPlant { get; set; }

	public PlantMixTreeNode(PlantType plantType)
	{
	}

	public int GetDirectChildrenCount()
	{
		return 0;
	}

	public int GetAllDescendantsCount()
	{
		return 0;
	}

	public bool CanMixInto(PlantType targetPlant)
	{
		return false;
	}

	public bool TryMixWith(PlantType otherPlant, out PlantType result)
	{
		result = default(PlantType);
		return false;
	}

	public void PrintTree()
	{
	}
}
