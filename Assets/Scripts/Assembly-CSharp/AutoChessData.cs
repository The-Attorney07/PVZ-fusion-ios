using System;
using System.Collections.Generic;

[Serializable]
public class AutoChessData
{
	public struct ExpProgressInfo
	{
		public int currentExpInLevel;

		public int expToNextLevel;

		public int currentLevel;

		public bool isMaxLevel;

		public string progressText;

		public ExpProgressInfo(int current, int needed, int level, bool isMax)
		{
			currentExpInLevel = 0;
			expToNextLevel = 0;
			currentLevel = 0;
			isMaxLevel = false;
			progressText = null;
		}
	}

	public List<PlantType> cards_store;

	public List<AutoChessCardData> cards_ready;

	public List<AutoChessCardData> cards_watingBattle;

	public AutoChessProgress currentProgress;

	public int sun;

	public int experience;

	public void RefreshStoreCards()
	{
	}

	public ExpProgressInfo GetExpProgress()
	{
		return default(ExpProgressInfo);
	}
}
