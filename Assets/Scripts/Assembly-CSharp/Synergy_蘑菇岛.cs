using System.Collections.Generic;

public class Synergy_蘑菇岛 : BaseSynergyData
{
	private int count;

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

	public void OnZombieTakeDamage(object obj)
	{
	}
}
