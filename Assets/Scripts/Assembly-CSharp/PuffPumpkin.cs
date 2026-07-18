using UnityEngine;

public class PuffPumpkin : Pumpkin
{
	public GameObject head1;

	public GameObject head2;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	protected override int GetDamage(int damage)
	{
		return 0;
	}

	protected override void ReplaceSprite()
	{
	}
}
