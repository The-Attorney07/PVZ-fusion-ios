using UnityEngine;

public class GloomShroom : Shooter
{
	protected GameObject center;

	protected float range;

	protected int maxRow;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override GameObject SearchZombie()
	{
		return null;
	}

	protected override GameObject SearchBoss()
	{
		return null;
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected virtual void AttackZombie()
	{
	}
}
