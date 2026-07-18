using System.Collections.Generic;

namespace GameLevel
{
	public abstract class TravelAdvantureLevelData : LevelData
	{
		private List<PlantType> plants;

		public override int LevelNumber => 0;

		public override LevelType LevelType => default(LevelType);

		protected virtual TravelAdvanture Level => default(TravelAdvanture);

		public override string Name => null;

		private PlantType PlantType => default(PlantType);

		public override void OnBoardAwake(Board board)
		{
		}

		public override void ReinforceZombie(Zombie zombie)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		private void AddPlant(PlantType thePlantType)
		{
		}

		private void OnCreateUltimateCard(CardUI card)
		{
		}

		protected virtual void OnWaveAdd()
		{
		}
	}
}
