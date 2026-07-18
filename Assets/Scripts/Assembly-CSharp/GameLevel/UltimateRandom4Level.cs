using System.Collections.Generic;

namespace GameLevel
{
	public class UltimateRandom4Level : RandomMix3Level
	{
		protected override ChallengeLevel Level => default(ChallengeLevel);

		public override string Name => null;

		public override SceneType SceneType => default(SceneType);

		public override List<ZombieType> SpawnZombies => null;

		public override void OnBoardAwake(Board board)
		{
		}

		protected override void GetBuffs(Board board)
		{
		}
	}
}
