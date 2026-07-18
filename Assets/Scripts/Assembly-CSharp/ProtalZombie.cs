using UnityEngine;

public class ProtalZombie : DoorZombie
{
	private int shootCount;

	protected override void Awake()
	{
	}

	public override GameObject DropArmor()
	{
		return null;
	}

	protected override void LoseHeadEvent()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void AnimShoot()
	{
	}

	protected override void SecondArmorBroken()
	{
	}
}
