using System.Collections.Generic;

public class Synergy_召唤师 : BaseSynergyData
{
	private float damage;

	private float x;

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

	private void OnZombieDeath(object obj)
	{
	}
}
