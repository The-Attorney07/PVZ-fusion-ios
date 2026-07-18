using System.Collections.Generic;
using UnityEngine;

public class FruitNinjaManager : MonoBehaviour
{
	private enum FruitStart
	{
		上方 = 0,
		左边 = 1,
		右边 = 2,
		下方 = 3
	}

	public static FruitNinjaManager Instance;

	[Header("游戏设置")]
	public bool isGameOver;

	public bool rogue;

	public bool combo;

	public int comboCount;

	[Header("水果设置")]
	public GameObject bombPrefab;

	public float spawnRate;

	public float minSpawnForce;

	public float maxSpawnForce;

	private Dictionary<FruitType, GameObject> FruitPrefabs;

	private readonly List<FruitType> allFruitTypes;

	private float timer;

	private Board board;

	private int lastWave;

	public readonly Dictionary<FruitBuffType, (string description, int count)> BuffDescriptions;

	private readonly Dictionary<FruitBuffType, int> buffCount;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SpawnObject()
	{
	}

	private FruitType GetFruitType()
	{
		return default(FruitType);
	}

	private Vector4 GetSpawnData()
	{
		return default(Vector4);
	}

	public FruitObject SpawnFruit(FruitType fruitType, Vector2 position, Vector2 force)
	{
		return null;
	}

	public void AddScore(float points)
	{
	}

	public void LoseScore(float value)
	{
	}

	public void ZombieDeath(Zombie zombie)
	{
	}

	public void ShowBuff()
	{
	}

	public bool TryGetBuffCount(FruitBuffType fruitBuffType, out int count)
	{
		count = default(int);
		return false;
	}

	public void GetNewBuff(FruitBuffType fruitBuffType)
	{
	}

	private void SpawnBomb(Vector2 position, float force)
	{
	}

	private bool TryGetLeftZombieX(out Zombie leftZombie)
	{
		leftZombie = null;
		return false;
	}
}
