using UnityEngine;

public class ScaredyNut : Plant
{
	public GameObject head;

	[SerializeField]
	private float timer;

	[SerializeField]
	private float timer2;

	protected override void FixedUpdate()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void ReplaceSprite()
	{
	}

	protected virtual void GetNearZombies()
	{
	}

	private void Action()
	{
	}

	protected virtual void ScaredEvent()
	{
	}
}
