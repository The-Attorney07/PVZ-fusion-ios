using UnityEngine;

public class DoomPuff : Plant
{
	private bool exploded;

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void AttackZombie()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
