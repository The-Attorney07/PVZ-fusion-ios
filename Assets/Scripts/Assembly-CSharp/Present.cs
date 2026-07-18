using System.Collections.Generic;

public class Present : Plant
{
	public bool buff;

	public int minCost;

	public bool ulti;

	protected override void Start()
	{
	}

	public virtual void AnimEvent()
	{
	}

	protected void RandomPlant()
	{
	}

	private void HappyRandomPlant()
	{
	}

	private bool SetLevelPlant(int theColumn, int theRow, PlantType theSeedType, int level)
	{
		return false;
	}

	public void SuperRandomPlant(bool free = true)
	{
	}

	private List<PlantType> GetPlants()
	{
		return null;
	}

	public static List<PlantType> GetPlantTypes()
	{
		return null;
	}
}
