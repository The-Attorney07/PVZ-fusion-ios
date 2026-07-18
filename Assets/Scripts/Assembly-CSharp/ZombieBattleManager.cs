using UnityEngine;

public class ZombieBattleManager : MonoBehaviour
{
	public static ZombieBattleManager Instance;

	public Zombie controlledZombie;

	private Vector2Int zombieBox;

	public int maxHealth;

	private bool lose;

	private float timer;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void SelectZombie(Zombie zombie)
	{
	}

	public void InitZombie()
	{
	}

	private void Update()
	{
	}

	private void MoveBox(int theColumn, int theRow)
	{
	}

	private Vector2 GetZombiePosition()
	{
		return default(Vector2);
	}
}
