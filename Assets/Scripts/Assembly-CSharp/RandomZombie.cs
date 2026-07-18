using UnityEngine;

public class RandomZombie : NormalZombie
{
	private bool summoned;

	public bool buff;

	protected override void FirstArmorFall()
	{
	}

	protected override void LoseHeadEvent()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	protected virtual Zombie SetRandomZombie(Vector3 pos)
	{
		return null;
	}

	private Zombie GetEveZombie(Vector3 pos)
	{
		return null;
	}

	protected virtual void RandomEvent(Zombie zombie)
	{
	}

	protected override bool Instead(int damage)
	{
		return false;
	}
}
