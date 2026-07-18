using System;

[Serializable]
public class FragileEffect : ZombieEffect
{
	public float duration;

	public float damageMutiplier;

	public override EffectType EffectType => default(EffectType);

	public FragileEffect(Zombie zombie, float damageMutiplier, float duration)
	{
	}

	public override void OnUpdate()
	{
	}
}
