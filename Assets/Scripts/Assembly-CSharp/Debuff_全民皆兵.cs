public class Debuff_全民皆兵 : BaseDebuff
{
	public override TravelDebuff BuffType => default(TravelDebuff);

	public override string GetDescription()
	{
		return null;
	}

	public override void ReinforceZombie(Zombie zombie)
	{
	}
}
