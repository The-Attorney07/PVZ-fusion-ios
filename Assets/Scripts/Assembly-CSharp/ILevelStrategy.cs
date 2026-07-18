using System.Collections.Generic;

public interface ILevelStrategy
{
	AdvantureLevel GetLevel();

	void SetupBoard(Board board);

	AdvantureMission CreateMission(Board board);

	int GetMaxWave();

	List<ZombieType> GetZombieTypes();

	PlantType GetBasePlant();

	List<PlantType> GetConveyPlants();

	List<PlantType> GetRandomPlantTypes();

	List<ZombieType> GetRandomZombieTypes();

	SceneType GetSceneType();

	string GetLevelName();

	string GetLevelTip();

	string GetMissionDescription(MissionResult result);

	string GetMissionAwardDescription(MissionResult result);

	void OnBoardStart(Board board);

	void InitCard(InitBoard initBoard);
}
