using System;

namespace GameLevel.OnLine
{
	[Serializable]
	public class OnlineLevelInfo
	{
		public string levelId;

		public string levelName;

		public string authorName;

		public string description;

		public string levelType;

		public int levelNumber;

		public string version;

		public long uploadTime;

		public int downloads;

		public float rating;

		public int ratingCount;

		public string fileUrl;

		public string UploadTimeFormatted => null;
	}
}
