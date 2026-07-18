using System.Collections.Generic;

public class NightPool3Strategy : BaseLevelStrategy
{
	public override AdvantureLevel GetLevel()
	{
		return default(AdvantureLevel);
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

	public override int GetMaxWave()
	{
		return 0;
	}

	public override string GetLevelName()
	{
		return null;
	}

	public override string GetMissionDescription(MissionResult result)
	{
		return null;
	}

	public override string GetMissionAwardDescription(MissionResult result)
	{
		return null;
	}

	public override AdvantureMission CreateMission(Board board)
	{
		return null;
	}

	public override void SetupBoard(Board board)
	{
	}
}
