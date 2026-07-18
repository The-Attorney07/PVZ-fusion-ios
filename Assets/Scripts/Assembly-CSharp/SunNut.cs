using UnityEngine;

public class SunNut : Producer
{
	private bool produceSun1;

	private bool produceSun2;

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	protected override void ReplaceSprite()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected override void FixedUpdate()
	{
	}
}
