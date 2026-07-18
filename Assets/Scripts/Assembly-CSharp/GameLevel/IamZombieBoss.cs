using System.Collections.Generic;

namespace GameLevel
{
	public class IamZombieBoss : ChallengeLevelData
	{
		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override SceneType SceneType => default(SceneType);

		public override string Name => null;

		public override int MaxWave => 0;

		public override List<ZombieType> PreselectCards_zombie => null;

		public override List<ZombieType> SpawnZombies => null;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}
	}
}
