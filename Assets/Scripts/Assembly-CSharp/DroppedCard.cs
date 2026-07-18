using UnityEngine;
using UnityEngine.UI;

public class DroppedCard : CardUI
{
	private const float gravity = 9.8f;

	private Vector2 velocity;

	private Vector2 startPosition;

	private float minY;

	private bool isLand;

	public int movingWay;

	public float lifeTime;

	private float existTime;

	private float flashTime;

	private bool flashing;

	private Image image1;

	private Image image2;

	public bool fallByBoss;

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	public void Fall()
	{
	}

	protected override void Update()
	{
	}

	private void PositionUpdate()
	{
	}

	private void PositionUpdate2()
	{
	}

	protected override void OnMouseDown()
	{
	}

	public override bool PickUp()
	{
		return false;
	}
}
