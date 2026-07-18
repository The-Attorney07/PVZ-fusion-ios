namespace GameLevel
{
	public abstract class SkinLevelData : LevelData
	{
		public override int LevelNumber => 0;

		public override LevelType LevelType => default(LevelType);

		protected virtual SkinLevel Level => default(SkinLevel);
	}
}
