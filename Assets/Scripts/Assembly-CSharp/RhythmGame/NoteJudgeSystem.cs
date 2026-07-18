using UnityEngine;

namespace RhythmGame
{
	public class NoteJudgeSystem
	{
		public enum JudgeResult
		{
			Perfect = 0,
			Great = 1,
			Good = 2,
			Miss = 3
		}

		private const float PERFECT_WINDOW = 0.07f;

		private const float GREAT_WINDOW = 0.12f;

		private const float GOOD_WINDOW = 0.15f;

		public JudgeResult Judge(float clickTime, float noteTargetTime)
		{
			return default(JudgeResult);
		}

		public int GetScore(JudgeResult result)
		{
			return 0;
		}

		public int GetDamage(JudgeResult result)
		{
			return 0;
		}

		public Color GetResultColor(JudgeResult result)
		{
			return default(Color);
		}

		public string GetResultText(JudgeResult result)
		{
			return null;
		}

		public JudgeResult JudgeHoldStart(float clickTime, float noteTargetTime)
		{
			return default(JudgeResult);
		}

		public bool JudgeHoldReleasedEarly(float releaseTime, float noteEndTime)
		{
			return false;
		}
	}
}
