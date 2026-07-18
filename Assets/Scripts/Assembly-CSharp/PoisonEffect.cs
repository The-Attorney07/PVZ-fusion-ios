using System;

[Serializable]
public class PoisonEffect : ZombieEffect
{
	public float duration;

	private float timer;

	public override EffectType EffectType => default(EffectType);

	public PoisonEffect(Zombie zombie, float duration)
	{
	}

	public override void OnStart()
	{
	}

	public override void OnUpdate()
	{
	}

	public override void OnRemove()
	{
	}
}
