using UnityEngine;

public class Jackbox_a : Zombie
{
	private Vector2 jumpPos2;

	private Vector2 range;

	private bool pause;

	private bool startJump;

	[SerializeField]
	private int wait;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	private void LandSound()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void FixedUpdate()
	{
	}

	private void PoloUpdate()
	{
	}

	protected override void LoseHeadEvent()
	{
	}

	private void JumpFail()
	{
	}

	public virtual void LoseJumper()
	{
	}

	protected override void PositionUpdate()
	{
	}

	protected override void DieEvent(int reason = 0)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected override void FirstArmorBroken()
	{
	}
}
