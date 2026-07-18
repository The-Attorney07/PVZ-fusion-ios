using System.Collections.Generic;

namespace GameLevel
{
	public class TreasureFateLevel : ChallengeLevelData
	{
		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override string Name => null;

		public override List<ZombieType> SpawnZombies => null;

		public override SceneType SceneType => default(SceneType);

		public override int MaxWave => 0;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		protected void GetBuffs(Board board)
		{
		}
	}
}
