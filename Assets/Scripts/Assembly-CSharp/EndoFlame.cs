using TMPro;
using UnityEngine;

public class EndoFlame : Plant
{
	public GameObject fertilizePrefab;

	private ZombieType _zombieType;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public ZombieType ZombieType
	{
		get
		{
			return default(ZombieType);
		}
		set
		{
		}
	}

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	protected override void FixedUpdate()
	{
	}

	protected override bool OnStarUp()
	{
		return false;
	}

	private void FireBullets()
	{
	}

	private void OnFire()
	{
	}

	protected override void DieEvent(DieReason reason = DieReason.Default)
	{
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
