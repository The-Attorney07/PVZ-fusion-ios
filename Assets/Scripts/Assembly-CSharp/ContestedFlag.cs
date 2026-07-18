using System.Collections.Generic;
using UnityEngine;

public class ContestedFlag : MonoBehaviour
{
	public GameObject plantFlag;

	public GameObject zombieFlag;

	public Board board;

	public Team team;

	public int theColumn;

	public int theRow;

	public List<Zombie> zombies;

	public List<Zombie> hypnoZombies;

	private float summonTimer;

	private int level;

	private float levelUpTimer;

	public void OnUpdate()
	{
	}

	private ZombieType GetZombieType()
	{
		return default(ZombieType);
	}

	private void FixedUpdate()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}

	private void ChangeTeam(Team team)
	{
	}

	public static ContestedFlag SetFlag(Board board, int theColumn, int theRow)
	{
		return null;
	}
}
