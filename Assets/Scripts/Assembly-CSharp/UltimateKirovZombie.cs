using UnityEngine;

public class UltimateKirovZombie : Zombie
{
	public GameObject weaponPrefab;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimShoot()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix = false, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}
}
