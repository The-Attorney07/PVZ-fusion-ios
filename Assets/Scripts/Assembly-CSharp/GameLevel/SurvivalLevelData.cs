namespace GameLevel
{
	public abstract class SurvivalLevelData : LevelData
	{
		public override int LevelNumber => 0;

		public override LevelType LevelType => default(LevelType);

		protected virtual SurvivalLevel Level => default(SurvivalLevel);
	}
}
