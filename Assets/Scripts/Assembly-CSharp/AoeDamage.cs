using System;
using UnityEngine;

public class AoeDamage : MonoBehaviour
{
	private static bool Bomb(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, int rangeRow, PlantType fromType)
	{
		return false;
	}

	private static void BombPotato(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, int rangeRow, Action<Zombie> action, PlantType fromType)
	{
	}

	public static void SmallBombPotato(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, PlantType fromType, Action<Zombie> action = null)
	{
	}

	public static void MidBombPotato(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, PlantType fromType, Action<Zombie> action = null)
	{
	}

	public static void SmallBomb(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, PlantType fromType)
	{
	}

	public static bool MidBomb(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, PlantType fromType)
	{
		return false;
	}

	public static void BigBomb(Vector3 position, float range, LayerMask layerMask, int theRow, int theDamage, PlantType fromType)
	{
	}

	public static bool InLandAoeRange(ZombieStatus theZombieStatus)
	{
		return false;
	}

	public static bool PotatoAoeRange(ZombieStatus theZombieStatus)
	{
		return false;
	}
}
