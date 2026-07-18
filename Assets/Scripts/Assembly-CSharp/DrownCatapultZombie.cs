using System.Collections.Generic;
using UnityEngine;

public class DrownCatapultZombie : CatapultZombie
{
	public List<GameObject> weapons;

	public List<GameObject> weapons2;

	public List<GameObject> damaged;

	protected override void Awake()
	{
	}

	protected override void CataUpdate()
	{
	}

	protected override void AnimShoot()
	{
	}

	protected void SetWeapon(Vector2 position)
	{
	}

	protected void DestoryWeapon2()
	{
	}

	private void AnimRelodeOver()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override int FirstArmorTakeDamage(int theDamage)
	{
		return 0;
	}

	public override void KillByCaltrop()
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Buttered(float time = 4f, bool sprite = true)
	{
	}
}
