using System;
using System.Collections.Generic;
using GameLevel;
using RhythmGame;

[Serializable]
public class GameConfig
{
	public int difficulty;

	public float gameSpeed;

	public float cameraSize;

	public float canvasMatch;

	public float snapassqutch;

	public float gameMusicVolume;

	public float gameSoundVolume;

	public bool strongUltiZombieInRandom;

	public bool leaderInRandom;

	public bool levelZombieInRandom;

	public bool enableBossHealthSlider;

	public bool autoEnterGame;

	public bool easyTravel;

	public bool shootingWithoutGlove;

	public bool disablelevelTutor;

	public bool wheatColor;

	public bool disablePreSelectInAdv;

	public bool distablexplodeFlash;

	public bool disableSolarStarEffect;

	public bool debug;

	public bool disableMenuAnim;

	public bool ra2Sound;

	public bool realEndless;

	public bool disableBoardStatistics;

	public PlayerSettings rhythmSettings;

	public LevelComplete levelComplete;

	public List<SavedCardGroup> savedCardGroups;

	public List<PlantType> meetPlants;

	public HashSet<PlantType> meetPlant_runTime;

	public List<TravelAdvanture> travelLevelCompleted;

	public HashSet<TravelAdvanture> travelLevelCompleted_runTime;

	public void OnLoad()
	{
	}

	public void BeforeSave()
	{
	}
}
