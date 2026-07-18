using System.Collections.Generic;
using UnityEngine;

public class Miasma : MonoBehaviour
{
	public float timer;

	public float maxTimer;

	public int theRow;

	public bool sniper;

	public bool big;

	public float range;

	public float dmgMultiplier;

	private LayerMask zombieLayer;

	private float lifeTimer;

	private float totalLifeTimer;

	private Vector3 randomVector;

	public static readonly List<Miasma> miasmas;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	public static Miasma SetMiasma(Vector2 position, int row, Board board, bool sniper = false, bool big = false)
	{
		return null;
	}
}
