using UnityEngine;

public class UltimateLittleFly : LittleFly
{
	private LayerMask layerMask;

	public bool small;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected override void AnimShoot()
	{
	}

	private void AttackZombie(Zombie zombie)
	{
	}

	protected override Zombie GetZombie()
	{
		return null;
	}

	private Zombie GetFlyingZombie()
	{
		return null;
	}

	protected bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
