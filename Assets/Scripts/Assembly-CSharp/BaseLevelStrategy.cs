using System.Collections.Generic;

public abstract class BaseLevelStrategy : ILevelStrategy
{
	public virtual AdvantureLevel GetLevel()
	{
		return default(AdvantureLevel);
	}

	public virtual void SetupBoard(Board board)
	{
	}

	public virtual AdvantureMission CreateMission(Board board)
	{
		return null;
	}

	public virtual int GetMaxWave()
	{
		return 0;
	}

	public virtual List<ZombieType> GetZombieTypes()
	{
		return null;
	}

	public virtual PlantType GetBasePlant()
	{
		return default(PlantType);
	}

	public virtual List<PlantType> GetConveyPlants()
	{
		return null;
	}

	public virtual List<PlantType> GetRandomPlantTypes()
	{
		return null;
	}

	public virtual List<ZombieType> GetRandomZombieTypes()
	{
		return null;
	}

	public virtual SceneType GetSceneType()
	{
		return default(SceneType);
	}

	public virtual string GetLevelName()
	{
		return null;
	}

	public virtual string GetLevelTip()
	{
		return null;
	}

	public virtual string GetMissionDescription(MissionResult result)
	{
		return null;
	}

	public virtual string GetMissionAwardDescription(MissionResult result)
	{
		return null;
	}

	public virtual void OnBoardStart(Board board)
	{
	}

	public virtual void InitCard(InitBoard board)
	{
	}
}
