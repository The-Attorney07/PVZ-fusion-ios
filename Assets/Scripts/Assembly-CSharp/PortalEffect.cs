using System;
using UnityEngine;

[Serializable]
public class PortalEffect : ZombieEffect
{
	public float duration;

	public GameObject portalGlow;

	public override bool HardControl => false;

	public override EffectType EffectType => default(EffectType);

	public PortalEffect(Zombie zombie, float duration)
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
