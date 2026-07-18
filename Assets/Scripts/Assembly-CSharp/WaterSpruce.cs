using TMPro;
using UnityEngine;

public class WaterSpruce : SpruceShooter
{
	public GameObject ice;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override Bullet Shoot1()
	{
		return null;
	}

	protected override BulletType GetBulletType()
	{
		return default(BulletType);
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
