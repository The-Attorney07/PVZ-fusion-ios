using UnityEngine;

public class SquashZombie : Zombie
{
	public Transform squashHead;

	public GameObject squashPrefab;

	private ZombieSquash squash;

	protected override void DieEvent(int reason = 0)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}
}
