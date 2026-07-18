using UnityEngine;

public class DiamondRandomZombie : RandomZombie
{
	public bool leader;

	protected override Zombie SetRandomZombie(Vector3 pos)
	{
		return null;
	}

	protected override void RandomEvent(Zombie zombie)
	{
	}
}
