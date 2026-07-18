using System.Collections.Generic;

public abstract class BaseSynergyData : BaseBuffData
{
	public HashSet<PlantType> plantsContained;

	public virtual SynergyType GetSynergyType()
	{
		return default(SynergyType);
	}

	public virtual void OnBoardEnd(Board board)
	{
	}

	public virtual List<SynergyLevelData> GetAllData()
	{
		return null;
	}

	public virtual SynergyLevelData GetData()
	{
		return null;
	}

	public virtual int GetMaxCount()
	{
		return 0;
	}
}
