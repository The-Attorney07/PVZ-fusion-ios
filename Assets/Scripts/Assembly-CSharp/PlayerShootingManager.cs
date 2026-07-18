using System.Collections.Generic;
using UnityEngine;

public class PlayerShootingManager : MonoBehaviour
{
	public static PlayerShootingManager Instance;

	public Board board;

	public Player player;

	public int moneyProduction;

	private bool first;

	private int lastWave;

	private int moneyWave;

	public List<Present> presents;

	public PlayerShootingMenu ShowBuff(bool first = false)
	{
		return null;
	}

	public void Evolution(bool zombie = true)
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static ZombieType GetZombieType(int wave, ZombieType theZombieType)
	{
		return default(ZombieType);
	}

	public void GetBuff(PlayerWeaponBuff playerBuff, PlayerWeaponType playerWeaponType)
	{
	}

	private void InitPlayer()
	{
	}

	public string GetDescription(PlayerWeaponBuff playerBuff)
	{
		return null;
	}
}
