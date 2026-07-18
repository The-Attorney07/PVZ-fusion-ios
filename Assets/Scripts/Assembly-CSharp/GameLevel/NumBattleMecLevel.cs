using System.Collections.Generic;

namespace GameLevel
{
	public class NumBattleMecLevel : ChallengeLevelData
	{
		private readonly List<SavePlantData> savePlantDatas;

		private int count;

		private int saveWave;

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

		private void SavePlants()
		{
		}

		public override bool GameOver(Board board)
		{
			return false;
		}
	}
}
