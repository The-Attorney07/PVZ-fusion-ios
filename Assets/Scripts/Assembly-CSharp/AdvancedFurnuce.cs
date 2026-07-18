using TMPro;
using UnityEngine;

public class AdvancedFurnuce : PineFurnace
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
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
