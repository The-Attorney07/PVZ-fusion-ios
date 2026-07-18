using UnityEngine;

public class FruitBlade : MonoBehaviour
{
	private Camera mainCamera;

	private Collider2D bladeCollider;

	private TrailRenderer trail;

	private Vector2 previousPosition;

	private FruitNinjaManager manager;

	public float minSliceVelocity;

	public bool auto;

	private bool clicking;

	private readonly float speed;

	private Vector2 direction;

	private float minX;

	private float maxX;

	private float minY;

	private float maxY;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void Start()
	{
	}

	private void CheckBoundaries()
	{
	}
}
