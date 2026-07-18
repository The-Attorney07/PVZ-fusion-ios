using UnityEngine;

public class Mower : MonoBehaviour
{
	public int theMowerRow;

	public MowerType theMowerType;

	public Transform axis;

	public bool started;

	public Board board;

	private readonly float speed;

	private Rigidbody2D rb;

	protected Animator anim;

	protected LayerMask zombieLayer;

	public int Column => 0;

	protected virtual void Awake()
	{
	}

	protected virtual void Update()
	{
	}

	public void MoveWaterUpdate()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	protected virtual void AttackZombie(Zombie zombie)
	{
	}

	public void StartMove()
	{
	}

	public void Die()
	{
	}
}
