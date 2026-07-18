using UnityEngine;

public class DolphinriderZ : Zombie
{
	private Vector2 jumpPos2;

	private Vector2 range;

	private bool willJumpFail;

	private Vector3 failPos;

	protected override void Start()
	{
	}

	public override void Die(int reason = 0)
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	public virtual void JumpOver()
	{
	}

	private void CreateWaterSplash()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected virtual void JumpFail()
	{
	}

	private bool FindTallNut(int theColumn, int theRow)
	{
		return false;
	}
}
