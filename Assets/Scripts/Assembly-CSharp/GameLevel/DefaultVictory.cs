namespace GameLevel
{
	public class DefaultVictory : BoardVictory
	{
		public override VictoryType VictoryType => default(VictoryType);

		protected override bool Check(Board board)
		{
			return false;
		}
	}
}
