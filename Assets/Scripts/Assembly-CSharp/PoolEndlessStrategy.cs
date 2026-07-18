using System.Collections.Generic;

public class PoolEndlessStrategy : BaseLevelStrategy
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

	public override void SetupBoard(Board board)
	{
	}

	public override void OnBoardStart(Board board)
	{
	}

	private bool TryGetData(out SurvivalData data)
	{
		data = null;
		return false;
	}
}
