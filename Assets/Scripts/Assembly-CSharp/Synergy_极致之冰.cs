using System.Collections.Generic;

public class Synergy_极致之冰 : BaseSynergyData
{
	private int freezeLevel;

	private float realDamage;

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
