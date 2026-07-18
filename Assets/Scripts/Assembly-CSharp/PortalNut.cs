using System.Collections.Generic;

public class PortalNut : WallNut
{
	private readonly float snapshotInterval;

	private float lastSnapshotTime;

	protected readonly List<(float time, int health)> healthSnapshots;

	private bool restored;

	protected float invincibleTimer;

	public override void Die(DieReason reason = DieReason.Default)
	{
	}

	protected virtual void Revive()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override void Update()
	{
	}

	protected virtual void SnapShot(int health)
	{
	}

	protected virtual void RestoreHealthFromSnapshot()
	{
	}
}
