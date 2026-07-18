using System.Collections.Generic;

namespace GameLevel
{
	public class OriginalEndless : SurvivalLevelData
	{
		protected override SurvivalLevel Level => default(SurvivalLevel);

		public override string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override SceneType SceneType => default(SceneType);

		public override int MaxWave => 0;

		public override List<ZombieType> SpawnZombies
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void OnBoardAwake(Board board)
		{
		}
	}
}
