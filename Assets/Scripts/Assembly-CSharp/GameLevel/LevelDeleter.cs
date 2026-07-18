namespace GameLevel
{
	public class LevelDeleter
	{
		private readonly LevelRegistry registry;

		public LevelDeleter(LevelRegistry registry)
		{
		}

		public bool DeleteLevel(LevelType levelType, int levelNumber)
		{
			return false;
		}

		private bool TryGetLevelFileName(LevelType levelType, int levelNumber, out string fileName)
		{
			fileName = null;
			return false;
		}

		private void ShowAllName()
		{
		}
	}
}
