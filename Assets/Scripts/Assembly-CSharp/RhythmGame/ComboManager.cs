using System;

namespace RhythmGame
{
	[Serializable]
	public class ComboManager
	{
		public int currentCombo;

		public int maxCombo;

		public int perfectCount;

		public int greatCount;

		public int goodCount;

		public int missCount;

		private const int COMBO_BONUS_THRESHOLD = 10;

		public void AddCombo(NoteJudgeSystem.JudgeResult result)
		{
		}

		public void ResetCombo()
		{
		}

		public int GetExtraBulletCount()
		{
			return 0;
		}
	}
}
