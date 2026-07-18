using System.Collections.Generic;

namespace GameLevel
{
	public class RandomMix3Level : ChallengeLevelData
	{
		protected float difficulty;

		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override string Name => null;

		public override List<ZombieType> SpawnZombies => null;

		public override int MaxWave => 0;

		public override SceneType SceneType => default(SceneType);

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardWin(Board board)
		{
		}

		public override void OnAnimUIOver(Board board)
		{
		}

		private float DynamicRandom(float good, float bad)
		{
			return 0f;
		}

		private int DynamicRandom(int good, int bad)
		{
			return 0;
		}

		protected virtual void UpdateDifficulty()
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		protected virtual void GetBuffs(Board board)
		{
		}
	}
}
