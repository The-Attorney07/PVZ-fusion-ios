using UnityEngine;

public class DolphinGatlingZombie : PeaDolphinriderZombie
{
	public GameObject head1;

	public GameObject head2;

	protected override void Start()
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override int GetDamage()
	{
		return 0;
	}

	protected override void AttributeEvent()
	{
	}
}
