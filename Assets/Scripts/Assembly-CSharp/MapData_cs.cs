using System.Collections.Generic;
using UnityEngine;

public static class MapData_cs
{
	public static readonly Dictionary<SceneType, string> SceneName;

	private static readonly Dictionary<SceneType, SceneType> OldToNewMap;

	public static GameObject GetMap(SceneType sceneType, Board board)
	{
		return null;
	}

	public static SceneType GetTravelSceneType(int round)
	{
		return default(SceneType);
	}

	public static SceneType GetRandomTravelSceneType()
	{
		return default(SceneType);
	}

	public static SceneType GetRandomTravelSceneType(int level)
	{
		return default(SceneType);
	}

	public static SceneType GetRogueSceneType(CampType campType, int level, int round)
	{
		return default(SceneType);
	}

	public static void SceneSettings(Board board, SceneType sceneType)
	{
	}

	public static string GetSceneName(SceneType sceneType)
	{
		return null;
	}

	public static SceneType GetNewSceneTypeFromOld(SceneType sceneType)
	{
		return default(SceneType);
	}
}
