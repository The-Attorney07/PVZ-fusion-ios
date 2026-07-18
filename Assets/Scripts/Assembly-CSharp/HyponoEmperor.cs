using UnityEngine;

public class HyponoEmperor : Plant
{
	public int restHealth;

	[SerializeField]
	protected float summonZombieTime;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	protected virtual void SummonUpdate()
	{
	}

	protected virtual void Summon()
	{
	}

	private void Summon_skin()
	{
	}

	private void SummonNormal()
	{
	}

	private void SummonStronger()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}
}
