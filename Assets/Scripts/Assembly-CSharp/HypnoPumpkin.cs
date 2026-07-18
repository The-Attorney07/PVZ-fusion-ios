using UnityEngine;

public class HypnoPumpkin : Pumpkin
{
	public GameObject[] mushes;

	private LayerMask m_layer;

	[SerializeField]
	protected Zombie m_zombie;

	protected override void Awake()
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
	{
	}

	protected override void Update()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	protected override bool Instead(int theDamage)
	{
		return false;
	}

	protected override void ReplaceSprite()
	{
	}
}
