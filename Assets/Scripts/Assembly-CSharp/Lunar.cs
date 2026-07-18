using System.Collections.Generic;
using UnityEngine;

public class Lunar : MonoBehaviour
{
	public static Lunar Instance;

	public GameObject line;

	public readonly List<LunarLine> lines;

	public bool red;

	private Board board;

	private float timer;

	private float summonTimer;

	public float lifeTimer;

	private readonly List<ZombieType> RedSummonZombies;

	private Zombie lockedZombie;

	private float lockedTimer;

	private LunarLine _attackLine;

	private LunarLine AttackLine => null;

	private bool God => false;

	private void Awake()
	{
	}

	public void Init()
	{
	}

	private void Update()
	{
	}

	private void RecoverUpdate()
	{
	}

	private void LiveUpdate()
	{
	}

	private void SummonUpdate()
	{
	}

	private HashSet<Vector2Int> GetFreeBoxes()
	{
		return null;
	}

	private void FixedUpdate()
	{
	}

	private void AttackUpdate()
	{
	}
}
