using System;

namespace GameLevel
{
	public class CustomLevelData : LevelData
	{
		public string levelId;

		public bool edit;

		public SerializedLevelData SerializedLevelData { get; set; }

		public override LevelType LevelType => default(LevelType);

		public Action<Board> CustomOnBoardAwake { get; set; }

		public Action<Board> CustomOnBoardStart { get; set; }

		public Action<Board> CustomOnAnimUIOver { get; set; }

		public Action<Plant> CustomReinforcePlant { get; set; }

		public Action<Zombie> CustomReinforceZombie { get; set; }

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		public override void OnAnimUIOver(Board board)
		{
		}

		public override void ReinforcePlant(Plant plant)
		{
		}

		public override void ReinforceZombie(Zombie zombie)
		{
		}

		private void SetupEditorMode(Board board)
		{
		}

		private void SetupEditorUI(Board board)
		{
		}

		private void SetupLevelEndSave(Board board)
		{
		}
	}
}
