using UnityEngine;

public class GardenBoundary : MonoBehaviour
{
	public GardenPlayer player;

	public Vector2 forceDirection;

	private bool playerIn;

	private float timer;

	private void FixedUpdate()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
	}
}
