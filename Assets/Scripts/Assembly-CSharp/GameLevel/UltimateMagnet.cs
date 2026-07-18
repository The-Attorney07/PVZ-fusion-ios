using System.Collections.Generic;

namespace GameLevel
{
	public class UltimateMagnet : TravelAdvantureLevelData
	{
		protected override TravelAdvanture Level => default(TravelAdvanture);

		public override SceneType SceneType => default(SceneType);

		public override List<ZombieType> SpawnZombies => null;

		public override int MaxWave => 0;

		public override List<PlantType> PreselectCards => null;

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		public override void OnAnimUIOver(Board board)
		{
		}
	}
}
