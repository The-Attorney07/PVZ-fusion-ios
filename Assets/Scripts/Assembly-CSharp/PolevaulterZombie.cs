using UnityEngine;

public class PolevaulterZombie : Zombie
{
	protected Vector2 jumpPos2;

	protected Vector2 range;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected virtual void PolUpdate()
	{
	}

	public void StartJump()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public virtual void JumpOver()
	{
	}

	public void PlayJumpSound1()
	{
	}

	public virtual void PlayJumpSound2()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected virtual void JumpFail()
	{
	}
}
