using TMPro;
using UnityEngine;

public class UltimateJalaNut : SuperJalaNut
{
	private float coolTime;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public void GetEnergy(int value)
	{
	}

	protected override void FixedUpdate()
	{
	}

	public override void TakeDamage(int damage, int damageType = 0)
	{
	}

	public override void SummonAndRecover()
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
