using TMPro;
using UnityEngine;

public class UltimateSunflower : Producer
{
	public GameObject blink;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public override bool SuperSkill()
	{
		return false;
	}

	protected override void ProduceSun()
	{
	}

	private void SunAction(int value)
	{
	}

	private void Shoot(int damage)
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
