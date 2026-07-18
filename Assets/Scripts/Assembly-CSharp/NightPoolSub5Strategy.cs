using System.Collections.Generic;

public class NightPoolSub5Strategy : BaseLevelStrategy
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

	public override SceneType GetSceneType()
	{
		return default(SceneType);
	}

	public override string GetLevelTip()
	{
		return null;
	}

	public override string GetLevelName()
	{
		return null;
	}
}
