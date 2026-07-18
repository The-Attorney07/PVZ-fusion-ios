using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
	public PlantType level;

	public SceneType sceneType;

	public int maxWave;

	public List<ZombieType> zombiesToAppear;

	public List<PrePlantData> prePlant;

	public List<PlantType> usePlant;

	public bool convay;

	public float convayTimer;

	public float gloveCD;

	public string tips;

	public int theSun;

	public float zombieHealthMultiplier;

	public float zombieSpeedAdder;

	public float nextWaveInterval;

	public float firstWaveCountdown;

	public LevelType levelType;

	public int levelNumber;
}
