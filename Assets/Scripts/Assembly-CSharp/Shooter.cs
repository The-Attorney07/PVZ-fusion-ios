public class Shooter : Attacker
{
	public float dreamTime;

	public int onShootTimes;

	protected float fastShootTimer;

	public bool fastShoot;

	protected override void Update()
	{
	}

	protected override void FixedUpdate()
	{
	}

	private void OnShoot()
	{
	}

	public Bullet AnimShoot()
	{
		return null;
	}

	protected void AnimShoot2()
	{
	}

	protected virtual Bullet Shoot1()
	{
		return null;
	}

	protected virtual Bullet Shoot2()
	{
		return null;
	}

	protected virtual BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected virtual BulletMoveWay GetBulletMoveWay()
	{
		return default(BulletMoveWay);
	}
}
