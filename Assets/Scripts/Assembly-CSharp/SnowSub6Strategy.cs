using System.Collections.Generic;

public class SnowSub6Strategy : BaseLevelStrategy
{
	public override AdvantureLevel GetLevel()
	{
		return default(AdvantureLevel);
	}

	public override int GetMaxWave()
	{
		return 0;
	}

	public override List<ZombieType> GetZombieTypes()
	{
		return null;
	}

	public override void OnBoardStart(Board board)
	{
	}

	public override PlantType GetBasePlant()
	{
		return default(PlantType);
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
