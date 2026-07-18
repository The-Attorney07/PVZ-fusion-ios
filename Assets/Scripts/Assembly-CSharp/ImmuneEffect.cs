public class ImmuneEffect : ZombieEffect
{
	public float duration;

	public override EffectType EffectType => default(EffectType);

	public ImmuneEffect(Zombie zombie, float duration)
	{
	}

	public override void OnUpdate()
	{
	}
}
