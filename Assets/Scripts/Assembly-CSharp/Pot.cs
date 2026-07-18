public class Pot : Plant
{
	public bool carry;

	public bool lowerPot;

	protected override void Awake()
	{
	}

	public override void TryBeDisable(float timer = 0f)
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void Crashed(int level = 0, int soundID = 0, Zombie zombie = null)
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void OnCreate(int theColumn, int theRow)
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	private void UniqueEffect(int theColumn, int theRow)
	{
	}
}
