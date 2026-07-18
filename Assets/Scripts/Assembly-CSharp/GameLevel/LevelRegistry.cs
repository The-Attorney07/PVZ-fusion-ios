using System.Collections.Generic;

namespace GameLevel
{
	public class LevelRegistry
	{
		private Dictionary<LevelType, int> MaxLevelNumbers;

		public static int LastLevel;

		public Dictionary<(LevelType, int), LevelData> PredefinedLevels { get; private set; }

		public Dictionary<(LevelType, int), LevelData> DynamicLevels { get; private set; }

		public void Clear()
		{
		}

		public void RegisterPredefinedLevel(LevelData levelData)
		{
		}

		public void RegisterDynamicLevel(LevelData levelData, bool newlevel = false)
		{
		}

		public bool TryGetLevel(LevelType levelType, int levelNumber, out LevelData levelData)
		{
			levelData = null;
			return false;
		}

		public bool TryGetCurrentLevel(out LevelData levelData)
		{
			levelData = null;
			return false;
		}

		public bool RemoveLevel(LevelType levelType, int levelNumber)
		{
			return false;
		}

		public List<CustomLevelData> GetAllDynamicLevels()
		{
			return null;
		}
	}
}
