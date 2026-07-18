using System.Collections.Generic;
using UnityEngine;

public class CreateZombie : MonoBehaviour
{
	public static CreateZombie Instance;

	private Board board;

	private static readonly Dictionary<ZombieType, ZombieType> DuckZombies;

	private void Awake()
	{
	}

	public static GameObject SetZombieInAlmanac(Vector3 position, ZombieType theZombieType)
	{
		return null;
	}

	public static GameObject CreateZombiePreview(ZombieType theZombieType, Color color, Transform parent, Vector2 position)
	{
		return null;
	}

	public static GameObject CreateZombieImage(ZombieType zombieType, Transform parent)
	{
		return null;
	}

	public Zombie SetZombie(int theRow, ZombieType theZombieType, float theX = 9.9f, bool isIdle = false)
	{
		return null;
	}

	public Zombie SetZombieWithMindControl(int theRow, ZombieType theZombieType, float theX = 9.9f, bool withEffect = false)
	{
		return null;
	}

	public void SetMindControlledZombieData(Zombie zombie)
	{
	}

	public void SetLayer(int theRow, Zombie zombie)
	{
	}

	private void SetTransform(GameObject zombie, Vector3 position)
	{
	}

	private void AddToList(Zombie zombie)
	{
	}

	private void GetZombieData(Zombie zombie, ZombieType theZombieType, bool isMindControlled = false)
	{
	}

	public static ZombieType GetDuckZombie(ZombieType zombieType)
	{
		return default(ZombieType);
	}
}
