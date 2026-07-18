using TMPro;
using UnityEngine;

public class IceLotus : Plant
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	protected override void Awake()
	{
	}

	protected override void AttributeEvent()
	{
	}

	public override void Charge()
	{
	}

	protected virtual void AnimRecover()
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
