using System;
using System.Collections.Generic;

[Serializable]
public class AdvantureData
{
	public List<AdvantureLevel> levelCompletedHard;

	public List<AdvantureLevel> levelCompleted;

	public List<MissionData> missionDatas;

	public List<TalentType> talents;

	public HashSet<TalentType> _talents;

	public bool hardMode;

	public int gameDifficulty;

	public AutoChessData autoChessData;

	public PlantDevelopData plantDevelopData;

	public int enpowerStarCount;

	public int enpowerStarCount_hard;

	private static readonly HashSet<AdvantureLevel> EndlessLevel;

	private static readonly Dictionary<AdvantureLevel, int> _levelStarMap;

	public int RestStar => 0;

	public void GetTalent(TalentType talentType)
	{
	}

	public void RemoveTalent(TalentType talentType)
	{
	}

	public void OnInit()
	{
	}

	public bool CheckTalent(TalentType talentType)
	{
		return false;
	}

	public bool GetResult(AdvantureLevel missionLevel, MissionResult matchResult)
	{
		return false;
	}

	public void MissonComplete(AdvantureLevel missionLevel, MissionResult matchResult)
	{
	}

	public int GetStars()
	{
		return 0;
	}

	private int GetUsedStars()
	{
		return 0;
	}

	private int GetLevelStar(AdvantureLevel level)
	{
		return 0;
	}

	public int GetSceneStars(SceneType sceneType)
	{
		return 0;
	}

	public static bool IsEndless(AdvantureLevel level)
	{
		return false;
	}
}
