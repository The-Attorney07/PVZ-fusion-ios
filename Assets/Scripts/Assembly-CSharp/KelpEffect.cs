using System;
using UnityEngine;

[Serializable]
public class KelpEffect : ZombieEffect
{
	public float duration;

	public GameObject kelp;

	public override bool SoftControl => false;

	public override EffectType EffectType => default(EffectType);

	public KelpEffect(Zombie zombie, float duration)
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
