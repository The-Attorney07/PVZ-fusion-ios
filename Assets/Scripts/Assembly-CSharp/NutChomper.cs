using UnityEngine;

public class NutChomper : Chomper
{
	private Sprite backCrack1;

	private Sprite backCrack2;

	private Sprite headCrack1;

	private Sprite headCrack2;

	private Sprite originBack;

	private Sprite originHead;

	private GameObject back;

	private GameObject head;

	private bool cracked1;

	private bool cracked2;

	protected override void Awake()
	{
	}

	protected override void Swallow()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void ReplaceSprite()
	{
	}
}
