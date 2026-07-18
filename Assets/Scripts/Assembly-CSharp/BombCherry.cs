using System;
using UnityEngine;

public class BombCherry
{
	[Header("爆炸配置")]
	public bool bulletFromZombie;

	public bool fromEnermy;

	public CherryBombType bombType;

	public PlantType fromType;

	public int bombRow;

	[Header("爆炸范围")]
	public Vector2 bombPosition;

	public int maxRow;

	public float range;

	public int damageToZombie;

	public Plant targetPlant;

	public Board board;

	public Action<Zombie> zombieAction;

	private int killCount;

	private bool realCherry;

	private int damageToPlant;

	private bool sputtering;

	public void Explode()
	{
	}

	private void PlantExplode()
	{
	}

	private void Explode(float range)
	{
	}

	private void HandlePlants(Plant plant)
	{
	}

	private void HandleGirdItem(GridItem gridItem)
	{
	}

	private void ZombieExplode(Vector2 explosionPosition, float explosionRadius)
	{
	}

	private void PlantTakeDamage(Plant plant)
	{
	}

	private bool CherryPumpkin(Plant plant)
	{
		return false;
	}
}
