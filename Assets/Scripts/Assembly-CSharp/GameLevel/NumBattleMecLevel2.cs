using System.Collections.Generic;

namespace GameLevel
{
	public class NumBattleMecLevel2 : ChallengeLevelData
	{
		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override string Name => null;

		public override SceneType SceneType => default(SceneType);

		public override int MaxWave => 0;

		public override List<ZombieType> SpawnZombies => null;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void ReinforceZombie(Zombie zombie)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}
	}
}
