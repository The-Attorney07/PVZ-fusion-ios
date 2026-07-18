using TMPro;
using UnityEngine;

public class MelonFume : Melonpult
{
	protected float timer;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	protected override void AttributeEvent()
	{
	}

	protected override void Update()
	{
	}

	protected virtual void TimerUpdate()
	{
	}

	protected override void PlantShootUpdate()
	{
	}

	protected override void UniqueEffect(Bullet bullet)
	{
	}

	protected override bool CheckRange(Zombie zombie)
	{
		return false;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
