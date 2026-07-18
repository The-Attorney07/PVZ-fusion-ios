public class SuperThreeGatling : ThreePeater
{
	private float timer;

	public int _p;

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override void Update()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	protected override void AttributeEvent()
	{
	}

	private void SuperShoot(float angle, float speed, float x, float y, BulletMoveWay bulletMoveWay, int row)
	{
	}
}
