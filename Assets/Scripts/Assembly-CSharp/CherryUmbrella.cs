using TMPro;
using UnityEngine;

public class CherryUmbrella : CornUmbrella
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public override void Block(Bullet bullet)
	{
	}

	protected override void BlockEffect(Zombie zombie)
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
