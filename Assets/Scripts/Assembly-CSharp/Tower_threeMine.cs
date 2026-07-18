using UnityEngine;

public class Tower_threeMine : TowerPlant
{
	private bool shooting;

	private float shootingTimer;

	private float shootingCD;

	protected override void Awake()
	{
	}

	public override void AnimShoot()
	{
	}

	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	protected override void Update()
	{
	}

	private void SuperUpdate()
	{
	}

	protected override bool Shootable()
	{
		return false;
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

	protected override bool CheckZombie(Zombie zombie)
	{
		return false;
	}

	protected override bool CheckGrave()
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
}
