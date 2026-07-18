using System.Collections.Generic;
using UnityEngine;

public class UltimateFootballZombie : BlackFootballZombie
{
	public List<GameObject> flags;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void AttackEffect(Plant plant)
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	public override void Charred(int damage = 1800, PlantType reportType = PlantType.Nothing, bool fix = false, DmgType damageType = DmgType.Carred)
	{
	}
}
