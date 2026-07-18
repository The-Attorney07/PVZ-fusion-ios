using System.Collections.Generic;

public class Synergy_爽快射击 : BaseSynergyData
{
	private float speeder;

	private readonly Dictionary<PlantType, float> restSpeed;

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

	private void OnPlantShoot(object obj)
	{
	}
}
