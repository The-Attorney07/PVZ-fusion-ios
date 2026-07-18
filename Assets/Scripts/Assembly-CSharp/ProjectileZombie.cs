using UnityEngine;

public class ProjectileZombie : Zombie
{
	public Vector2 v;

	public Vector2 a;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void UpdateHealthText()
	{
	}

	private void RbUpdate()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void PositionUpdate()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override void SetJalaed()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Garliced(bool playSound = false, bool certainRow = false)
	{
	}

	public override void SetPoison(float time = 10f)
	{
	}

	public override void SetPortaled(float timer = 1.5f)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetEmbered(bool ulti = false)
	{
	}

	public override void BeSmall(float scale = 0.7f)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	protected override void OnTriggerExit2D(Collider2D collision)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}
}
