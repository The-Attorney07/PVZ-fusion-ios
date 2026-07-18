using UnityEngine;

public class CaltropPot : Pot
{
	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	protected override void Update()
	{
	}

	protected virtual void ReadyToAttack()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void KillCar()
	{
	}

	private void AnimAttack()
	{
	}
}
