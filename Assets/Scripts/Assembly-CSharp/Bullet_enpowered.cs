using System;
using System.Collections.Generic;

public class Bullet_enpowered : Bullet_pierce
{
	public HashSet<Empowerment> empowerments;

	public Action<Zombie> extraEffect;

	public override void InitData()
	{
	}

	protected override void SetPenetrationTime()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}
}
