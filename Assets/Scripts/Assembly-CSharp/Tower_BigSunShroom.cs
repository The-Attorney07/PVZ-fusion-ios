using TMPro;
using UnityEngine;

public class Tower_BigSunShroom : TowerProducer
{
	private float amplifier;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public override string GetUniqueText()
	{
		return null;
	}

	public override void Upgrade(TowerUpgradeType towerUpgradeType)
	{
	}

	public void ChargeBySun(CoinSun sun)
	{
	}

	private void SunAction(int value)
	{
	}

	protected override void ProduceSun()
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
