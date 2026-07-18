using System;

namespace GameLevel
{
	public abstract class BoardVictory
	{
		public virtual VictoryType VictoryType { get; set; }

		public Action Victiory { get; set; }

		public int CheckCount { get; set; }

		public void OnUpdate(Board board)
		{
		}

		protected virtual bool Check(Board board)
		{
			return false;
		}

		public void Win()
		{
		}
	}
}
