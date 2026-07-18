using System.Collections.Generic;
using UnityEngine;

public class Weapon_sword : PlayerWeapon
{
	public List<Weapon_sword_item> swords;

	private readonly float rotationRadius;

	private readonly float rotationSpeed;

	public GameObject swordPrefab;

	private readonly List<BigSword> bigSwords;

	public GameObject bigSwordPrefab;

	public void AttackZombie(Zombie zombie)
	{
	}

	protected override void Shoot()
	{
	}

	private void AttackZombie(Vector2 position)
	{
	}

	public override void OnUpdate()
	{
	}

	private Weapon_sword_item GetSword()
	{
		return null;
	}
}
