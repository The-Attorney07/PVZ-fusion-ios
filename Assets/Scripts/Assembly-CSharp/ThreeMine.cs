using UnityEngine;

public class ThreeMine : ThreePeater
{
	private bool shooting;

	private float shootingTimer;

	[SerializeField]
	private float shootingCD;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
	}

	private bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	private Zombie DetectFirstZombie()
	{
		return null;
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	private void Explode()
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}
}
