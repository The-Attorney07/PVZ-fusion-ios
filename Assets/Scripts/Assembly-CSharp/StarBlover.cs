using UnityEngine;

public class StarBlover : Blover
{
	private bool attracting;

	protected Bullet_star[] starBullets;

	[SerializeField]
	private Vector2 center;

	private readonly float radius;

	private readonly float transitionSpeed;

	private GameObject head;

	protected int maxBullets;

	protected override void Awake()
	{
	}

	protected override void AnimBlow()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void SetAccelerateTime()
	{
	}

	private bool AddNode(Bullet_star starBullet)
	{
		return false;
	}

	protected void RemoveNode(Bullet_star starBullet)
	{
	}

	protected override void Update()
	{
	}

	protected virtual void StarsUpdate()
	{
	}

	protected void MoveToCircle(Bullet_star star)
	{
	}

	protected void RotateOnCircle(Bullet_star star)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
