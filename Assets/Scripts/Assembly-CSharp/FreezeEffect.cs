using System;
using UnityEngine;

[Serializable]
public class FreezeEffect : ZombieEffect
{
	public float duration;

	public GameObject iceTrap;

	public override bool HardControl => false;

	public override EffectType EffectType => default(EffectType);

	public FreezeEffect(Zombie zombie, float duration)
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
