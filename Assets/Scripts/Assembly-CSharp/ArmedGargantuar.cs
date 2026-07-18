using System.Collections.Generic;
using UnityEngine;

public class ArmedGargantuar : Gargantuar
{
	private enum EyeType
	{
		Red = 0,
		Blue = 1,
		Green = 2,
		Yellow = 3
	}

	private EyeType eyeType;

	public SpriteRenderer head;

	public List<Sprite> headSprites;

	public SpriteRenderer helmet;

	public List<Sprite> helmetSprites;

	private bool full1;

	private bool full2;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	protected override void FirstArmorBroken()
	{
	}

	protected override void AnimCrash()
	{
	}

	private void AnimCrash2()
	{
	}

	protected override void CrashPlant(Plant plant, bool crash)
	{
	}

	public override void SetJalaed()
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

	public override void SetPoison(float time = 10f)
	{
	}

	public override void AddPoisonLevel()
	{
	}

	public override void KnockBack(float x, KnockBackReason reason = KnockBackReason.ByUmbrella)
	{
	}

	protected override void SetWeapon()
	{
	}

	private void SetEyeType()
	{
	}

	protected override void BodyTakeDamage(int theDamage)
	{
	}
}
