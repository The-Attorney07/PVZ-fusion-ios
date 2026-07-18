using UnityEngine;

public class JackboxZombie : Zombie
{
	public AudioSource audioSource;

	public bool audioSourcePlaying;

	public float popCountDown;

	protected float originalCountDown;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	public void Pop()
	{
	}

	public override int GetDamage(int theDamage, DmgType theDamageType, bool fix = false, PlantType fromType = PlantType.Nothing)
	{
		return 0;
	}

	protected virtual void AnimExplode()
	{
	}

	protected void Explode()
	{
	}

	protected override void Start()
	{
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void Unfreezing()
	{
	}

	public override void Buttered(float time = 4f, bool sprite = false)
	{
	}

	protected override void UnButtered()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	private bool AvaliableToPlay()
	{
		return false;
	}

	protected override void LoseHeadEvent()
	{
	}
}
