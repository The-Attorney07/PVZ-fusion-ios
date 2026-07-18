using System;

[Serializable]
public abstract class ZombieEffect : BaseEffect
{
	public Zombie zombie;

	private bool rwkr;

	public virtual bool SoftControl { get; }

	public virtual bool HardControl { get; }

	public override void OnStart()
	{
	}

	public override void OnUpdate()
	{
	}

	private void RwkrActive()
	{
	}

	public override void OnRemove()
	{
	}

	protected void InheritFields<T>(T originalEffect) where T : ZombieEffect
	{
	}
}
