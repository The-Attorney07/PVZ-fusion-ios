using UnityEngine;
using UnityEngine.Rendering;

public class SniperPea : Shooter
{
	private int attackCount;

	protected GameObject ac;

	protected SortingGroup r;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	private void AcPositionUpdate()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected virtual void AttackZombie(Zombie zombie, int damage, DmgType theDamageType = DmgType.Shieldless)
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override bool SearchUniqueZombie(Zombie zombie)
	{
		return false;
	}
}
