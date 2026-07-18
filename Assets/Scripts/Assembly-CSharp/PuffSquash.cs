using UnityEngine;

public class PuffSquash : Plant
{
	private enum Status
	{
		Default = 0,
		Moving = 1,
		Waiting = 2,
		Crashing = 3,
		Crashed = 4
	}

	public Transform shadow;

	private Status status;

	private float timer;

	private bool back;

	private readonly float speed;

	private Vector3 jumpTargetPosition;

	public Collider2D col;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void NextStatus()
	{
	}

	private void AnimJump()
	{
	}

	private new Zombie SearchZombie()
	{
		return null;
	}

	private void AnimCrash()
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}
}
