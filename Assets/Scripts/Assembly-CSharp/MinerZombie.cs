using UnityEngine;

public class MinerZombie : Zombie
{
	public AudioSource audioSource;

	public bool audioSourcePlaying;

	protected override void Start()
	{
	}

	private bool AvaliableToPlay()
	{
		return false;
	}

	public override void SetFreeze(float time, int theFreezeLevel = 0)
	{
	}

	public override void SetCold(float time, int coldLevel = 0, bool freeze = false)
	{
	}

	protected override void Update()
	{
	}

	private void MinerUpdate()
	{
	}

	protected override void OnTriggerStay2D(Collider2D collision)
	{
	}

	private void Surprised()
	{
	}

	protected override void ChangeArmSpirte(GameObject arm)
	{
	}

	private void ChangeStatus()
	{
	}

	public void Rise()
	{
	}
}
