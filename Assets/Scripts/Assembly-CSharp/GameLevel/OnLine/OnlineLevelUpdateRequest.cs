using System;

namespace GameLevel.OnLine
{
	[Serializable]
	public class OnlineLevelUpdateRequest
	{
		public string levelName;

		public string authorName;

		public string levelData;
	}
}
