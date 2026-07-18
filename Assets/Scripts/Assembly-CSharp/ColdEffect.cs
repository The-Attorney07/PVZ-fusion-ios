using System;

[Serializable]
public class ColdEffect : ZombieEffect
{
	public float duration;

	public float coldSpeed;

	public override bool SoftControl => false;

	public override EffectType EffectType => default(EffectType);

	public ColdEffect(Zombie zombie, float coldSpeed, float duration)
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
