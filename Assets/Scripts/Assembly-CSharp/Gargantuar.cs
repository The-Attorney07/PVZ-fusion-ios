using UnityEngine;

public class Gargantuar : Zombie
{
	public static Collider2D[] sharedCols;

	protected LayerMask _LayerMask;

	protected override void Awake()
	{
	}

	protected virtual void SetWeapon()
	{
	}

	protected override void Start()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	private void AttackUpdate()
	{
	}

	protected virtual Zombie AnimThrow()
	{
		return null;
	}

	protected virtual void AnimCrash()
	{
	}

	private bool Crashable(Plant plant)
	{
		return false;
	}

	protected virtual void CrashPlant(Plant plant, bool crash)
	{
	}

	public override void PlayFallSound()
	{
	}

	private void PlayDieSound()
	{
	}

	protected override bool GetLadder(Plant plant)
	{
		return false;
	}

	protected virtual int GetCols()
	{
		return 0;
	}
}
