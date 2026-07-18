using System;
using System.Collections.Generic;

[Serializable]
public class IZData
{
	public List<SavePlantData> plants;

	public int theSun;

	public List<ZombieType> zombietTypes;

	public int dropSunPerPlant;

	public int recommendDifficulty;

	public int redlineColumn;

	public SceneType sceneType;

	public string tips;
}
