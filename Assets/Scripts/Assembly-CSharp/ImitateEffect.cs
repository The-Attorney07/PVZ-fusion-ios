using UnityEngine;

public class ImitateEffect : BaseEffect
{
	[SerializeField]
	private Plant plant;

	[SerializeField]
	private float timer;

	[SerializeField]
	private int count;

	public override EffectType EffectType => default(EffectType);

	public ImitateEffect(Plant plant, float timer)
	{
	}

	private void TimeUp()
	{
	}

	public override void OnUpdate()
	{
	}
}
