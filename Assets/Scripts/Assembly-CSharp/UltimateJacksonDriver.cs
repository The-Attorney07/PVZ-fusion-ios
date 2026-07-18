using UnityEngine;

public class UltimateJacksonDriver : JacksonDriver
{
	public Animator jackson;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void TakeDamage(DmgType theDamageType, int theDamage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	protected override void BodyTakeDamage(int theDamage)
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

	public override void KillByCaltrop()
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
}
