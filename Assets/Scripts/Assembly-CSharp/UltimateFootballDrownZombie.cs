using System.Collections.Generic;
using UnityEngine;

public class UltimateFootballDrownZombie : FootballDrown
{
	public GameObject weapon;

	public GameObject w;

	private readonly Dictionary<int, Zombie> zombies;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void Start()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override DrownProjectile GetDrownWeapon()
	{
		return null;
	}

	public override void SetMindControl(int controlLevel = 0)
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
