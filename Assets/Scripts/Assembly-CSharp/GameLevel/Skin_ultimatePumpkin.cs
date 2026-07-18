using System.Collections.Generic;

namespace GameLevel
{
	public class Skin_ultimatePumpkin : SkinLevelData
	{
		protected override SkinLevel Level => default(SkinLevel);

		public override SceneType SceneType => default(SceneType);

		public override int MaxWave => 0;

		public override string Name => null;

		public override List<ZombieType> SpawnZombies => null;

		public override List<PlantType> PreselectCards => null;

		public override int CardCount => 0;

		public override List<PlantDataManager.PlantData> PlantDatas => null;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}
	}
}
