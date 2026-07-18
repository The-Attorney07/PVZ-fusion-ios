using System;

[Serializable]
public abstract class BaseEffect
{
	public bool first;

	public float totalDuration;

	public virtual EffectType EffectType { get; }

	public virtual void OnStart()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnRemove()
	{
	}

	public virtual void OnCover()
	{
	}
}
