namespace GameLevel
{
	public abstract class ChallengeLevelData : LevelData
	{
		public override int LevelNumber => 0;

		public override LevelType LevelType => default(LevelType);

		protected virtual ChallengeLevel Level => default(ChallengeLevel);
	}
}
