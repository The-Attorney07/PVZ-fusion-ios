using UnityEngine;

public class Bullet_pierce : Bullet
{
	protected override void OnTriggerEnter2D(Collider2D collision)
	{
	}

	public override void InitData()
	{
	}

	protected virtual void SetPenetrationTime()
	{
	}

	public override void TrackZombie(Zombie zombie)
	{
	}
}
