using UnityEngine;

public class PaperCherryZ : ArmorZombie
{
	public float theZombieAttackInterval;

	private float theZombieAttackCountDown;

	protected override void SecondArmorBroken()
	{
	}

	protected override void SecondArmorFall()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	public void AngrySound()
	{
	}

	protected override void Update()
	{
	}

	private void ZombieShootUpdate()
	{
	}

	public virtual Bullet AnimShoot()
	{
		return null;
	}

	private void Angry()
	{
	}
}
