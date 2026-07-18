using UnityEngine;

public class LegionSniperZombie : Zombie
{
	public override void SetMindControl(int controlLevel = 0)
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void AnimShoot()
	{
	}

	protected override void OnFixedUpdate()
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}
}
