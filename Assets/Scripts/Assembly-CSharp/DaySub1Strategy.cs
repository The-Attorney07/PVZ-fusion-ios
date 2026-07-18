using System.Collections.Generic;

public class DaySub1Strategy : BaseLevelStrategy
{
	public override AdvantureLevel GetLevel()
	{
		return default(AdvantureLevel);
	}

	public override void SetupBoard(Board board)
	{
	}

	public override int GetMaxWave()
	{
		return 0;
	}

	public override List<ZombieType> GetZombieTypes()
	{
		return null;
	}

	public override PlantType GetBasePlant()
	{
		return default(PlantType);
	}

	public override List<PlantType> GetConveyPlants()
	{
		return null;
	}

	public override SceneType GetSceneType()
	{
		return default(SceneType);
	}

	public override string GetLevelName()
	{
		return null;
	}

	public override string GetLevelTip()
	{
		return null;
	}
}
