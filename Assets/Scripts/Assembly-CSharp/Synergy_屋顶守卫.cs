using System.Collections.Generic;

public class Synergy_屋顶守卫 : BaseSynergyData
{
	public override SynergyType GetSynergyType()
	{
		return default(SynergyType);
	}

	public override List<SynergyLevelData> GetAllData()
	{
		return null;
	}

	public override void OnBoardStart(Board board)
	{
	}

	public override void ReinforcePlant(Board board, Plant plant)
	{
	}
}
