using UnityEngine;

public class ChomperSquash : Squash
{
	protected override Vector2 Range => default(Vector2);

	protected override void ActionOnZombie(Zombie zombie)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override void UpdateZombieList()
	{
	}
}
