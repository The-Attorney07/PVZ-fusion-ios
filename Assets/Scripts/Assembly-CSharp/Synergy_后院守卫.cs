using System.Collections.Generic;

public class Synergy_后院守卫 : BaseSynergyData
{
	private int count;

	private int maxCount;

	private float damageMultiplier;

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

	public void OnZombieDeath(object obj)
	{
	}
}
