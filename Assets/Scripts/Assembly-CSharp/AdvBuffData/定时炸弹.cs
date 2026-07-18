namespace AdvBuffData
{
	public class 定时炸弹 : BaseBuff<AdvBuff>
	{
		public override AdvBuff BuffType => default(AdvBuff);

		public override string GetDescription()
		{
			return null;
		}

		public override void OnSelect(Board board)
		{
		}

		public override void OnBoardStart(Board board)
		{
		}
	}
}
