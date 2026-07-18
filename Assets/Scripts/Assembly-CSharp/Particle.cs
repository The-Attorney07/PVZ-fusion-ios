using UnityEngine;

public class Particle : MonoBehaviour
{
	public ParticleType theParticleType;

	public Vector3 originalScale;

	protected float existTimer;

	private float maxTimer;

	protected virtual void Awake()
	{
	}

	private void OnParticleSystemStopped()
	{
	}

	public void InitParticle()
	{
	}

	protected virtual void Update()
	{
	}

	public void Die()
	{
	}
}
