using UnityEngine;

public class ZombieJackson : Zombie
{
	private float moonWalkTime;

	private readonly GameObject[] dancer;

	protected bool isMoonWalkFinish;

	private bool isAbledToAttack;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void PointOver()
	{
	}

	protected virtual ZombieType GetZombieType()
	{
		return default(ZombieType);
	}

	private void AnimSummon()
	{
	}

	private GameObject SetZombie(float x, int row)
	{
		return null;
	}

	public override void SetMindControl(int controlLevel = 0)
	{
	}

	private void LookForward()
	{
	}

	private void LookBack()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	private void AdjustAttackPosition()
	{
	}

	protected virtual void StopMoonWalk()
	{
	}
}
