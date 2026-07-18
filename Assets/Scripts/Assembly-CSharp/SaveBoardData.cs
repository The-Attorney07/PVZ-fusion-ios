using System;
using System.Collections.Generic;

[Serializable]
public class SaveBoardData
{
	public BoardStatistics boardStatistics;

	public SceneType sceneType;

	public bool isBoardSaved;

	public int theBoardSun;

	public int theBoardMoney;

	public float theBoardPoints;

	public int theCurrentSurvivalRound;

	public int theEndlessSurvivalMaxRound;

	public long startTime;

	public List<JigSawData> jigSawDatas;
}
