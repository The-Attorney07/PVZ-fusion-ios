using UnityEngine;

public class Bullet_star : Bullet
{
	public float accelerateTime;

	public float angularSpeed;

	public float angle;

	public bool movingToCircle;

	public Vector2 targetPosition;

	public bool track;

	private Transform star;

	public override void InitData()
	{
	}

	protected override void Update()
	{
	}

	protected override void HitZombie(Zombie zombie)
	{
	}

	protected override void HitPlant(Plant plant)
	{
	}

	public override void HitLand()
	{
	}

	protected override Zombie GetNearestZombie()
	{
		return null;
	}

	protected override void MoveDieUpdate(Vector2 currentPosition)
	{
	}
}
