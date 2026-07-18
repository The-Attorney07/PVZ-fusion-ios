using System;
using UnityEngine;

[Serializable]
public class ButterEffect : ZombieEffect
{
	public bool showButter;

	public float duration;

	public GameObject butter;

	public override bool HardControl => false;

	public override EffectType EffectType => default(EffectType);

	public ButterEffect(Zombie zombie, float duration, float value)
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
