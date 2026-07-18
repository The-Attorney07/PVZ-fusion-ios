using UnityEngine;

public class SnowShieldZombie : Zombie
{
	private LayerMask bulletLayer;

	private bool bounding;

	protected override void Awake()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	protected override void SecondArmorBroken()
	{
	}

	protected override void SecondArmorFall()
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void Update()
	{
	}

	private void ReboundUpdate()
	{
	}

	private Collider2D[] GetCollider2Ds(float range, float range2)
	{
		return null;
	}

	private Vector2 GetReboundCenter(float range)
	{
		return default(Vector2);
	}

	private void AnimRebound()
	{
	}
}
