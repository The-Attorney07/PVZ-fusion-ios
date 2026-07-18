using UnityEngine;

public class PaperCherryZ95 : PaperZombie
{
	public float theZombieAttackInterval;

	private float theZombieAttackCountDown;

	protected override void Start()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void Update()
	{
	}

	private void ZombieShootUpdate()
	{
	}

	public virtual Bullet AnimShoot()
	{
		return null;
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetJalaed()
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}
}
