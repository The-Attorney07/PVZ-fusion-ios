using System.Collections.Generic;

public class ZombieEndoFlame : Plant
{
	private readonly List<ZombieType> zombieTypes;

	protected override void Awake()
	{
	}

	public override void Recover(float health, DamageType damageType = DamageType.Default, bool particle = true)
	{
	}

	public override void GetShield(float value)
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void Start()
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
