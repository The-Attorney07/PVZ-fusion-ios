using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ParticleManager : MonoBehaviour
{
	public Dictionary<ParticleType, ObjectPool<Particle>> pools;

	public static ParticleManager Instance;

	private void Awake()
	{
	}

	public Particle SetParticle(ParticleType particleType, Vector2 position, int layerRow = 11, bool lim = true, float scale = 0f)
	{
		return null;
	}

	private Particle CreateParticle(ParticleType particleType)
	{
		return null;
	}

	private void GetParticle(Particle obj)
	{
	}

	private void ReleaseParticle(Particle obj)
	{
	}

	private void DestoryParticle(Particle obj)
	{
	}
}
