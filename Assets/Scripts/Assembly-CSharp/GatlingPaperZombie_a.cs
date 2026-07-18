using UnityEngine;

public class GatlingPaperZombie_a : Zombie
{
	public GameObject head_default;

	public GameObject head_angry;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void SecondArmorFall()
	{
	}

	protected virtual void AnimShoot()
	{
	}

	public void Angry()
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}
}
