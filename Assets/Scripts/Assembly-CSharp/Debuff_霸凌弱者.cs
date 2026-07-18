public class Debuff_霸凌弱者 : BaseDebuff
{
	public override TravelDebuff BuffType => default(TravelDebuff);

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

	private void OnPlantDeath(object obj)
	{
	}
}
