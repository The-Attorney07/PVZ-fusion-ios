using System.Collections.Generic;

public class RandomChallengeStrategy : BaseLevelStrategy
{
	public bool lockScene;

	public bool lockZombie;

	private SceneType sceneType;

	private List<ZombieType> zombies;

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

	public override string GetLevelTip()
	{
		return null;
	}

	public void Unlock()
	{
	}

	public override string GetMissionDescription(MissionResult result)
	{
		return null;
	}

	public override AdvantureMission CreateMission(Board board)
	{
		return null;
	}

	public override void InitCard(InitBoard board)
	{
	}
}
