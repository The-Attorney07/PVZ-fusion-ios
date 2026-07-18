using UnityEngine;

public class LanternCactus : Cactus
{
	private ParticleSystem lightShine;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected override Bullet Shoot2()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	private void AttackZombieInAir()
	{
	}

	private void AttackZombieInLand()
	{
	}
}
