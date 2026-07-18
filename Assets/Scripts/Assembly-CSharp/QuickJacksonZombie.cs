using UnityEngine;

public class QuickJacksonZombie : ZombieJackson
{
	private ParticleSystem particle;

	protected override void Awake()
	{
	}

	protected override ZombieType GetZombieType()
	{
		return default(ZombieType);
	}

	protected override void Start()
	{
	}

	protected override void StopMoonWalk()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void PositionUpdate()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix = false, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}
}
