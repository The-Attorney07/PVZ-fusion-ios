using UnityEngine;

public class Tentacle : MonoBehaviour
{
	public Board board;

	public int waterRow;

	public Vector3 waterPosition;

	public int damage;

	public Zombie targetZombie;

	public bool grab;

	public UltimateSeaShroom.Status status;

	public UltimateSeaShroom plant;

	private int count;

	private Animator anim;

	private float timer;

	private readonly float speed;

	private bool eat;

	private PlantType FromType => default(PlantType);

	private void Awake()
	{
	}

	private void Grab()
	{
	}

	private void GetNearestWaterBox(int currentRow, int currentColumn)
	{
	}

	private void GrabOver()
	{
	}

	private void Update()
	{
	}

	private bool CheckZombie2(Zombie zombie)
	{
		return false;
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}
}
