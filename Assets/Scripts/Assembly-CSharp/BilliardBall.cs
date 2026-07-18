using UnityEngine;

public class BilliardBall : MonoBehaviour
{
	public enum BilliardBallType
	{
		Normal = 0,
		Cherry = 1,
		Ice = 2,
		Iron = 3,
		Hypno = 4,
		Sun = 5
	}

	public Rigidbody2D rb;

	private Vector2 v;

	private Transform axis;

	private SpriteRenderer r;

	public BilliardBallType theBallType;

	private void Awake()
	{
	}

	public void Hit(Vector2 rodPositon, float force)
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}
}
