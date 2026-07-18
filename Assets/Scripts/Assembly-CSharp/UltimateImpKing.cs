using UnityEngine;

public class UltimateImpKing : BoatImp
{
	public override void Die(int reason = 0)
	{
	}

	protected override void OnDodge()
	{
	}

	protected override void Start()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override int GetReason(int reason)
	{
		return 0;
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void SetKelped(float time, bool land = false)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void AnimPop()
	{
	}

	public override void DestoryZombie()
	{
	}
}
