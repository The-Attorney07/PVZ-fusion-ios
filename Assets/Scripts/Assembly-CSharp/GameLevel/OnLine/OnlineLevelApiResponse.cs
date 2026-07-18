using System;

namespace GameLevel.OnLine
{
	[Serializable]
	public class OnlineLevelApiResponse
	{
		public bool success;

		public string levelId;

		public string error;

		public string message;
	}
}
