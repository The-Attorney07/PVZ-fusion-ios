using System.Collections.Generic;
using UnityEngine;

public class TrainingDummy : Zombie
{
	private long lastDamage;

	private long currentSecondDamage;

	private readonly Queue<float> last10SecondDamages;

	private float dpsUpdateTimer;

	public long totalDamage;

	public float CurrentDPS { get; private set; }

	public float Average10SecDPS { get; private set; }

	public long LastDamage => 0L;

	public override void TakeDamage(DmgType theDamageType, int damage, PlantType reportType = PlantType.Nothing, bool fix = false)
	{
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}

	protected override void Update()
	{
	}

	private void UpdateDPSRecords()
	{
	}

	public override void UpdateHealthText()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public override void SetPortaled(float timer = 1.5f)
	{
	}
}
