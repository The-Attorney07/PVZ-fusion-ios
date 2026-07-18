using System.Collections.Generic;
using UnityEngine;

public class FreezedPlant : GridItem
{
	public float health;

	public float maxHealth;

	private bool dying;

	private bool set;

	public PlantType thePlantType;

	public GameObject g;

	public GameObject iceTrap;

	public GameObject iceTrap2;

	public SavePlantData savedData;

	public bool saved;

	private static readonly Dictionary<PlantType, ZombieType> TurnDic;

	public void TakeDamage(float value, Team team)
	{
	}

	public void InitFreezedPlant(PlantType thePlantType)
	{
	}

	private void SetEntity(Team team)
	{
	}

	public PlantType GetPlantType(int index)
	{
		return default(PlantType);
	}

	private ZombieType GetZombieType()
	{
		return default(ZombieType);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void HitBullet(Bullet bullet)
	{
	}

	private void FixedUpdate()
	{
	}
}
