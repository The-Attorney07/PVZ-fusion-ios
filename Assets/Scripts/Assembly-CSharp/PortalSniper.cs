public class PortalSniper : SniperPea
{
	protected override void Start()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void OnPlantShoot(object obj)
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void AttackZombie(Zombie zombie, int damage, DmgType theDamageType = DmgType.Shieldless)
	{
	}
}
