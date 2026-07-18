public class Debuff_随从强化 : BaseDebuff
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
