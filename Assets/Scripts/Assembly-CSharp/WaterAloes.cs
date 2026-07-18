using TMPro;
using UnityEngine;

public class WaterAloes : Thrower
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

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
