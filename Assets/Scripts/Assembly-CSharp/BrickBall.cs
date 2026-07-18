using UnityEngine;

public class BrickBall : MonoBehaviour
{
	public PlantType thePlantType;

	public Transform paddle;

	public Rigidbody2D rb;

	public float speed;

	public bool isLaunched;

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}

	public void Die()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void SimulateCollisionBounce(Collider2D collision)
	{
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
	}
}
