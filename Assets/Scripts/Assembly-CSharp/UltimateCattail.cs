using TMPro;
using UnityEngine;

public class UltimateCattail : CattailPlant
{
	public Transform laserFrom;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void AttributeEvent()
	{
	}

	public void ChargeByFire(int value = 1)
	{
	}

	private void AnimLaserUp()
	{
	}

	private void AnimLaserOver()
	{
	}

	protected override Bullet Shoot1()
	{
		return null;
	}

	public override GameObject InitText()
	{
		return null;
	}

	public override void UpdateText()
	{
	}
}
