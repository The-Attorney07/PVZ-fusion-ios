using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PVPRandomManager : MonoBehaviour
{
	public static PVPRandomManager Instance;

	public Board board;

	public float sun;

	public List<TextMeshPro> texts;

	private readonly List<Vector2Int> playerPlantGrids;

	private readonly List<Vector2Int> playerZombieGrids;

	private readonly List<Vector2Int> aiPlantGrids;

	private readonly List<Vector2Int> aiZombieGrids;

	public int p1Health;

	public int p2Health;

	private float speed;

	private float timer;

	private float timerUntilStart;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void AISetZombie()
	{
	}

	public void PlayerSetZombie()
	{
	}

	public bool PlayerSetPlant()
	{
		return false;
	}

	private void AISetPlant()
	{
	}

	public void ZombieEnterHouse(Zombie zombie)
	{
	}

	private void DamagePlayer1()
	{
	}

	private void DamagePlayer2()
	{
	}
}
