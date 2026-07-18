public class Debuff_领袖强化 : BaseDebuff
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
