public class Debuff_逆行炼狱 : BaseDebuff
{
	public override TravelDebuff BuffType => default(TravelDebuff);

	public override string GetDescription()
	{
		return null;
	}

	public override void ReinforcePlant(Board board, Plant plant)
	{
	}
}
