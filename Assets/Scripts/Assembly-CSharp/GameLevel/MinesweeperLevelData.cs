namespace GameLevel
{
	public class MinesweeperLevelData : ChallengeLevelData
	{
		protected override ChallengeLevel Level => default(ChallengeLevel);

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

		public override int MaxWave
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override SceneType SceneType
		{
			get
			{
				return default(SceneType);
			}
			set
			{
			}
		}

		public override void OnBoardAwake(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}

		public override bool ClickCard(CardUI card)
		{
			return false;
		}

		public override void ReinforcePlant(Plant plant)
		{
		}
	}
}
