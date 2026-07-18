using TMPro;
using UnityEngine;

public class WaterBamboo : Bamboo
{
	public GameObject ice;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void CrashWithZombie(Zombie zombie, float x)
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
