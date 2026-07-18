using UnityEngine;

public class UltimatePaperZombie : Zombie
{
	public Transform shoot2;

	private bool a;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimShoot()
	{
	}

	private Plant GetTargetPlant()
	{
		return null;
	}

	private void AnimShoot2()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void KillByCaltrop()
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void SecondArmorFall()
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}
}
