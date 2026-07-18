using System;
using System.Collections.Generic;

namespace GameLevel
{
	[Serializable]
	public class LevelComplete
	{
		public List<CompleteData> completeDatas;

		private readonly Dictionary<(LevelType levelType, int levelNumber), CompleteData> completeDictionary;

		public void BeforeSave()
		{
		}

		public void OnLoad()
		{
		}

		public bool TryGetClearanceRate(LevelType levelType, int levelNumber, out float rate)
		{
			rate = default(float);
			return false;
		}

		public void StartLevel(LevelType levelType, int levelNumber)
		{
		}

		public void LevelVictory(LevelType levelType, int levelNumber)
		{
		}
	}
}
