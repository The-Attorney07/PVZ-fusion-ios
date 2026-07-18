using System.Collections.Generic;

public class Synergy_磁力科技 : BaseSynergyData
{
	private int energy;

	private float damage;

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

	private void OnZombieTakeDamage(object obj)
	{
	}
}
