using UnityEngine;

public class LilyPad : Plant
{
	protected BoxCollider2D[] col;

	private SpriteRenderer r;

	private float growTime;

	private float growSpeed;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	private void SummonUpdate()
	{
	}

	protected virtual void MixUpdate()
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	private void ChangeSprite(PlantType type)
	{
	}

	private bool AllowChange(PlantType theSeedType)
	{
		return false;
	}
}
