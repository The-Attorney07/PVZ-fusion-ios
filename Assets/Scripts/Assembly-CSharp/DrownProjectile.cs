using UnityEngine;

public class DrownProjectile : AirProjectile
{
	public bool land;

	private float existTime;

	private bool hit;

	public Plant targetPlant;

	public bool horizontal;

	public bool free;

	public bool big;

	public bool cold;

	protected override void OnFixedUpdate()
	{
	}

	public void SetTarget(Vector2 startPosition, Plant targetPlant)
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
	}
}
