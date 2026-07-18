using System.Collections.Generic;
using UnityEngine;

public class ExploreDataManager : MonoBehaviour
{
	public static Dictionary<PlantType, LevelData> levelDataDic;

	public static void LoadData()
	{
	}

	private static void LoadFile(string fileName, string jsonData)
	{
	}

	public static LevelData GetLevelData(PlantType thePlantType)
	{
		return null;
	}

	public static LevelData GetExploreData(int level)
	{
		return null;
	}
}
